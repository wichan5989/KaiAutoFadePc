using System.Net.Sockets;
using System.Buffers.Binary;
using System.Text;
namespace KaiAutoFadePc;
internal sealed class Mixer:IDisposable {
 readonly UdpClient udp=new();
 public Mixer(string host){udp.Connect(host,10023);}
 static byte[] Str(string s){var b=Encoding.ASCII.GetBytes(s);Array.Resize(ref b,(b.Length+4)&~3);return b;}
 async Task Send(string path,float? value=null){var b=Str(path);if(value.HasValue){var v=new byte[4];BinaryPrimitives.WriteInt32BigEndian(v,BitConverter.SingleToInt32Bits(value.Value));b=b.Concat(Str(",f")).Concat(v).ToArray();}await udp.SendAsync(b,b.Length);}
 async Task<int> Read(string path,string tag,CancellationToken ct){await Send(path);using var timeout=CancellationTokenSource.CreateLinkedTokenSource(ct);timeout.CancelAfter(900);while(true){var p=(await udp.ReceiveAsync(timeout.Token)).Buffer;int i=0;string Field(){int start=i;while(i<p.Length&&p[i]!=0)i++;if(i>=p.Length)throw new InvalidDataException();var s=Encoding.ASCII.GetString(p,start,i-start);i=(i+4)&~3;return s;}if(Field()!=path||Field()!=tag||i+4>p.Length)continue;return BinaryPrimitives.ReadInt32BigEndian(p.AsSpan(i,4));}}
 public async Task<float> Fader(string path,CancellationToken ct)=>BitConverter.Int32BitsToSingle(await Read(path,",f",ct));
 public async Task Check(CancellationToken ct){if(await Read("/-stat/lock",",i",ct)!=0)throw new InvalidOperationException("Mixer locked");}
 public static float Db(double db)=>(float)(db>=-10?(db+30)/40:db>=-30?(db+50)/80:db>=-60?(db+70)/160:(db+90)/480);
 public async Task Ramp(string path,float target,bool up,CancellationToken ct){await Check(ct);float start=await Fader(path,ct);if(!float.IsFinite(start)||start<0||start>1)throw new InvalidDataException("Invalid fader");if(up&&start>=target)return;var clock=System.Diagnostics.Stopwatch.StartNew();while(true){ct.ThrowIfCancellationRequested();float p=Math.Min(1,clock.ElapsedMilliseconds/5000f);await Send(path,start+(target-start)*p);if(p>=1)break;await Task.Delay(50,ct);}if(Math.Abs(await Fader(path,ct)-target)>.005f)throw new InvalidOperationException("Fader readback mismatch");}
 public async Task Shutdown(string path,CancellationToken ct){for(int i=0;i<5;i++){await Task.Delay(1000,ct);if(Math.Abs(await Fader(path,ct))>.001f)throw new InvalidOperationException("Fader moved");}await Check(ct);if(Math.Abs(await Fader(path,ct))>.001f)throw new InvalidOperationException("Fader moved");ct.ThrowIfCancellationRequested();var v=new byte[4];BinaryPrimitives.WriteInt32BigEndian(v,2);var b=Str("/-stat/lock").Concat(Str(",i")).Concat(v).ToArray();await udp.SendAsync(b,b.Length);await Task.Delay(500,ct);if(await Read("/-stat/lock",",i",ct)!=2)throw new InvalidOperationException("Shutdown unconfirmed");}
 public void Dispose()=>udp.Dispose();
}
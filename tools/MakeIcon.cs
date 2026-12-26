using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
class MakeIcon {
 static byte[] Frame(int n) {
   using(var bitmap = new Bitmap(n,n,PixelFormat.Format32bppArgb))
   using(var g = Graphics.FromImage(bitmap))
   using(var stream = new MemoryStream()){
     g.SmoothingMode = SmoothingMode.AntiAlias;
     g.ScaleTransform(n/64f,n/64f);
     g.FillEllipse(new SolidBrush(Color.FromArgb(20,44,59)),1,1,62,62);
     var mint = Color.FromArgb(125,244,218);
     var ring = new Pen(mint,5f){StartCap=LineCap.Round,EndCap=LineCap.Round};
     g.DrawArc(ring,7,7,50,50,-15,300);
     var hands = new Pen(Color.White,5f){StartCap=LineCap.Round,EndCap=LineCap.Round,LineJoin=LineJoin.Round};
     g.DrawLines(hands,new PointF[]{new PointF(32,16),new PointF(32,32),new PointF(43,39)});
     g.FillEllipse(new SolidBrush(mint),45,10,9,9);
     bitmap.Save(stream,ImageFormat.Png);
     return stream.ToArray();
   }
 }
 public static void Main() {
   int[] sizes = {16,20,24,32,40,48,64,96,128,256};
   using(var w=new BinaryWriter(File.Create("assets/clock.ico"))){
     w.Write((short)0);w.Write((short)1);w.Write((short)sizes.Length);
     int offset=6+16*sizes.Length;
     var frames=Array.ConvertAll(sizes, Frame);
     for(int i=0;i<sizes.Length;i++){
       w.Write((byte)sizes[i]);w.Write((byte)sizes[i]);w.Write((short)0);
       w.Write((short)1);w.Write((short)32);w.Write(frames[i].Length);w.Write(offset);
       offset+=frames[i].Length;
     }
     foreach(var bytes in frames)w.Write(bytes);
   }
 }
}

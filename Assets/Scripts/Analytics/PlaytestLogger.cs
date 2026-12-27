using System;
using System.IO;
using System.Globalization;
namespace Nightwire {
public sealed class PlaytestLogger {
    public int deaths,alerts,silent,loud,above,arrows,hits,hidden;
    public float seconds,exposed;
    public string error;
    public static readonly string Header="stage,result,total_seconds,deaths,alerts,stealth_kills,combat_kills,high_kills,arrows,hits,exposed_seconds,restealth";
    public void Write(string folder,int stage,string result){
        if(string.IsNullOrEmpty(folder))return;
        try{
            Directory.CreateDirectory(folder);
            var path=Path.Combine(folder,"playtest.csv");
            if(!File.Exists(path))File.WriteAllText(path,Header+Environment.NewLine);
            File.AppendAllText(path,string.Format(CultureInfo.InvariantCulture,
                "{0},{1},{2:F3},{3},{4},{5},{6},{7},{8},{9},{10:F3},{11}\n",
                stage,result,seconds,deaths,alerts,silent,loud,above,arrows,hits,exposed,hidden));
        }catch(Exception ex){error=ex.Message;}
    }
}
}
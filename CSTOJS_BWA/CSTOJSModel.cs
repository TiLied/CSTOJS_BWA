using System.ComponentModel.DataAnnotations;
using CSharpToJavaScript;

namespace CSTOJS_BWA;

public class CSTOJSModel : CSTOJSOptions
{
	[Required]
	public string CSString { get; set; } = string.Empty;

	public string JSString { get; set; } = string.Empty;

	public bool Display { get; set; } = true;
	
	
	public bool BWA_DisableConsoleOutput { get; set; } = false;
	
	public int BWA_EnableModules { get; set; } = 1;

	public string BWA_CustomCSNamesToJS  { get; set; } = string.Empty;
	public string BWA_AddSBAtTheTop { get; set; } = string.Empty;
	public string BWA_AddSBAtTheBottom { get; set; } = string.Empty;
}


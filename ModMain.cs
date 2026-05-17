[assembly:MelonGame("Ninja Kiwi","BloonsTD6")]
[assembly:MelonInfo(typeof(Mothership.SC2ModMain),Mothership.ModHelperData.Name,Mothership.ModHelperData.Version,"Silentstorm")]
namespace Mothership{
    public class SC2ModMain:MelonMod{
		public static System.Random Rand=new System.Random();
    }
}
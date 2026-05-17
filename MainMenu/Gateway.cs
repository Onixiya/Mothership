/*using Il2CppAssets.Scripts.Unity;
using Il2CppInterop.Runtime.Attributes;
using System.Collections;
using static Mothership.MainMenu.TaldarimMainMenu;
namespace Mothership.MainMenu{
        [RegisterTypeInIl2Cpp]
        public class GatewayBehavior:CustomInteractable{
            public GatewayBehavior(IntPtr ptr):base(ptr){}
            public Animator AnimCtrl;
            public Il2CppArrayBase<ParticleSystem>PartSys;
            public bool Working;
            public GameObject Slayer;
            public GameObject SlayerWarp;
            public void Start(){
                AnimCtrl=GetComponent<Animator>();
                PartSys=GetComponentsInChildren<ParticleSystem>();
                Slayer=transform.GetChild(6).gameObject;
                Slayer.active=false;
                SlayerWarp=transform.GetChild(7).gameObject;
                SlayerWarp.active=false;
                SlayerWarp.transform.localPosition=Slayer.transform.localPosition;
            }
            public override void Interact(){
                if(!Working){
                    MelonCoroutines.Start(Work());
                }
            }
            [HideFromIl2Cpp]
            public IEnumerator Work(){
                Working=true;
                AnimCtrl.Play("Gateway-TransformStart");
                foreach(ParticleSystem partSys in PartSys){
                    partSys.Play();
                }
                yield return new WaitForSeconds(3);
				Game.instance.audioFactory.PlaySound(new("gateway-clip"),"Gateway",1,1,0,true,null,false,false,true,Il2CppAssets.Scripts.Unity.Bridge.AudioType.FX);
                SlayerWarp.active=true;
                yield return new WaitForSeconds(7);
                SlayerWarp.active=false;
                Slayer.active=true;
                AnimCtrl.Play("Gateway-TransformEnd");
				Game.instance.audioFactory.PlaySound(new("slayer-clip"),"Gateway",1,1,0,true,null,false,false,true,Il2CppAssets.Scripts.Unity.Bridge.AudioType.FX);
                yield return new WaitForSeconds(3.3f);
				Game.instance.audioFactory.PlaySound(new("slayer-blink"),"Gateway",1,1,0,true,null,false,false,true,Il2CppAssets.Scripts.Unity.Bridge.AudioType.FX);
                Slayer.active=false;
                Working=false;
            }
        }
}
*/
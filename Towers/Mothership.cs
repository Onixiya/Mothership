using Il2CppAssets.Scripts;
using Il2CppAssets.Scripts.Simulation.Towers.Weapons;
using Il2CppAssets.Scripts.Unity.Display;

namespace Mothership{
    public class Mothership:SC2Tower{
        public override string Name=>"TaldarimMothership";
        public override Faction TowerFaction=>Faction.Protoss;
		public override bool ShowUpgradeMenu=>false;
		public override bool AddToShop=>false;
		public override bool Hero=>true;
		public override int Order=>2;
        public override string BundleName=>"mothership.bundle";
		[RegisterTypeInIl2Cpp]
		public class MothershipCom:MonoBehaviour{
			public MothershipCom(IntPtr ptr):base(ptr){}
			public Dictionary<string,int>Units=new(){{"AttackModel_CarrierWarpIn",4},{"AttackModel_DestroyerWarpIn1",4},
				{"AttackModel_DestroyerWarpIn2",8},{"AttackModel_PhoenixWarpIn",4}};
			public Dictionary<string,int>UnitsSpawned=new(){{"AttackModel_CarrierWarpIn",0},{"AttackModel_DestroyerWarpIn1",0},
				{"AttackModel_DestroyerWarpIn2",0},{"AttackModel_PhoenixWarpIn",0}};
		}
		public override Dictionary<string,Il2CppSystem.Type>Components=>new(){{$"{Name}-Prefab",Il2CppType.Of<MothershipCom>()},
			{$"{Name}-FathershipPrefab",Il2CppType.Of<MothershipCom>()}};
        public override TowerModel[]GenerateTowerModels(){
            return new TowerModel[]{
                Level1(),
				Level2(),
				Level3(),
				Level4(),
				Level5(),
				Level6(),
				Level7(),
				Level8(),
				Level9(),
				Level10(),
				Level11(),
				Level12(),
				Level13(),
				Level14(),
				Level15(),
				Level16(),
				Level17(),
				Level18(),
				Level19(),
				Level20()
            };
		}
		//did some basic shit with desmos and figured out the xp ratio for pat fusty, 1.55
		public override UpgradeModel[]GenerateUpgradeModels(){
			List<UpgradeModel>upgradeList=new(){new($"{Name} Level 1",0,255,new(),0,1,0,"",$"{Name} Level 1")};
			for(int i=2;i<21;i++){
				if(i>9){
					//avoids it going too high
					upgradeList.Add(new($"{Name} Level "+i,0,(int)Math.Round(upgradeList.Last().xpCost*1.1),new(),0,i-1,0,"",
                        $"{Name} Level "+i));
				}else{
					upgradeList.Add(new($"{Name} Level "+i,0,(int)Math.Round(upgradeList.Last().xpCost*1.55),new(),0,i-1,0,"",
                        $"{Name} Level "+i));
				}
			}
			return upgradeList.ToArray();
		}
		//am tempted to turn some of this into how mod helper does it to avoid hard coding it like this
		//but i don't want to make it seem like i'm copying how it does it one for one
		public override HeroDetailsModel GenerateHeroDetails(){
            LocManager.textTable.Add(Name,"Tal'darim Mothership");
			LocManager.textTable.Add($"{Name} Description","Capital ships often found leading the Tal'darim Death Fleet");
            LocManager.textTable.Add($"{Name} Short Description","Capital Ship");
			string timeWarpDesc="Temporarily warps time and space in a small area to slow bloons down";
			string blinkDesc="Teleports to a nearby area";
			string deathFleetDesc="Warps in 4 temporary Destroyers with beefed up range and damage";
            LocManager.textTable.Add("Time Warp Ability Description",timeWarpDesc);
            LocManager.textTable.Add("Blink Ability Description",blinkDesc);
            LocManager.textTable.Add("Summon Death Fleet Ability Description",deathFleetDesc);
			LocManager.textTable.Add($"{Name} Level 1 Description","Fires charged psionic bolts at bloons");
			LocManager.textTable.Add($"{Name} Level 2 Description","Further range");
			LocManager.textTable.Add($"{Name} Level 3 Description","Increases damage dealt");
			LocManager.textTable.Add($"{Name} Level 4 Description",$"Time Warp: {timeWarpDesc}");
			LocManager.textTable.Add($"{Name} Level 5 Description","Adds more pierce and faster attack speed");
			LocManager.textTable.Add($"{Name} Level 6 Description","Even further range");
			LocManager.textTable.Add($"{Name} Level 7 Description","Deals more damage");
			LocManager.textTable.Add($"{Name} Level 8 Description",$"Blink: {blinkDesc}");
			LocManager.textTable.Add($"{Name} Level 9 Description","Time warp affects up to BFB's and slows down by 50%");
			LocManager.textTable.Add($"{Name} Level 10 Description","Upgrades to a Mothership. Victory has come");
			LocManager.textTable.Add($"{Name} Level 11 Description","Blink no longer has a range limit and decreases the cooldown");
			LocManager.textTable.Add($"{Name} Level 12 Description","Increases the duration and range of Time Warp");
			LocManager.textTable.Add($"{Name} Level 13 Description","Faster attack speed");
			LocManager.textTable.Add($"{Name} Level 14 Description","Increases attack range");
			LocManager.textTable.Add($"{Name} Level 15 Description","Detects camo bloons");
			LocManager.textTable.Add($"{Name} Level 16 Description",$"Summon Death Fleet: {deathFleetDesc}");
			LocManager.textTable.Add($"{Name} Level 17 Description","Decreases Time Warp cooldown");
			LocManager.textTable.Add($"{Name} Level 18 Description","All bloon types can now be damaged and affected by abilities");
			LocManager.textTable.Add($"{Name} Level 19 Description","Summonning the Death Fleet warps in 3 more Destroyers");
			LocManager.textTable.Add($"{Name} Level 20 Description","Upgrades to a Fathership. Ultimate expression of Tal'darim might");
            return new(Name,0,20,1,0,0,false);
		}
		public override SkinData HeroSkin(){
			//won't let me add stuff by a collection init
			Il2CppSystem.Collections.Generic.List<StorePortraits>portraits=new();
			portraits.Add(new(){asset=new($"Ui[{Name}-CorePortrait]"),levelTxt="1"});
			portraits.Add(new(){asset=new($"Ui[{Name}-Portrait]"),levelTxt="10"});
			portraits.Add(new(){asset=new($"Ui[{Name}-FathershipPortrait]"),levelTxt="20"});
			SkinData skin=ScriptableObject.CreateInstance<SkinData>();
			skin.name=Name;
			skin.skinName=$"{Name} Short Description";
			skin.description=$"{Name} Description";
			skin.baseTowerName=Name;
			skin.mmCost=0;
			skin.icon=new($"Ui[{Name}-Button]");
			skin.iconSquare=new($"Ui[{Name}-HeroIcon]");
			skin.isDefaultTowerSkin=true;
			skin.textMaterialId="Gwendolin";
			skin.StorePortraitsContainer=new(){
				items=portraits
			};
			skin.unlockedVoiceSound=new($"{Name}-Birth");
			skin.unlockedEventSound=skin.unlockedVoiceSound;
            skin.SwapSpriteContainer=new(){items=new()};
			SkinData gwenSkin=GameData.Instance.skinsData.SkinList.items.First(a=>a.name=="Gwendolin");
			skin.backgroundBanner=gwenSkin.backgroundBanner;
			skin.fontMaterial=gwenSkin.fontMaterial;
			skin.backgroundColourTintOverride=gwenSkin.backgroundColourTintOverride;
			return skin;
		}
		public TowerModel Base(TowerModel model,int tier){
			model.tier=tier;
			model.name=$"{Name} {model.tier}";
			model.tiers[0]=model.tier;
			model.upgrades=new UpgradePathModel[]{new($"{Name} Level {model.tier+1}",$"{Name} {model.tier+1}")};
			List<string>appliedUpgrades=model.appliedUpgrades.ToList();
			appliedUpgrades.Add($"{Name} Level {model.tier}");
			model.appliedUpgrades=appliedUpgrades.ToArray();
			return model;
		}
        public TowerModel Level1(){
			TowerModel mothership=gameModel.GetTowerFromId("WizardMonkey").Clone<TowerModel>();
            mothership.mods=new(0);
			mothership.baseId=Name;
			mothership.name=Name;
			mothership.portrait=new($"Ui[{Name}-CorePortrait]");
			mothership.icon=new($"Ui[{Name}-Icon]");
            mothership.doesntRotate=true;
			mothership.cost=975;
            mothership.radius=1;
            mothership.range=40;
			mothership.towerSet=TowerSet.Hero;
            mothership.display=new($"{Name}-CorePrefab");
			mothership.tier=1;
			mothership.tiers=new(new[]{1,0,0});
			mothership.upgrades=new UpgradePathModel[]{new($"{Name} Level {mothership.tier+1}",$"{Name} {mothership.tier+1}")};
			mothership.appliedUpgrades=new(0);
			List<Model>mothershipBehav=mothership.behaviors.ToList();
            mothershipBehav.Add(SelectedSoundModel.Clone());
			DisplayModel mothershipDisplay=mothershipBehav.GetModel<DisplayModel>();
            mothershipDisplay.positionOffset=new(0,0,200);
            mothershipDisplay.display=new(mothership.display.guidRef);
			mothershipBehav.Add(new HeroModel("HeroModel",1,1));
            AttackModel repulsor=mothershipBehav.GetModel<AttackModel>();
            repulsor.range=mothership.range;
            repulsor.behaviors.GetModel<RotateToTargetModel>().rotateTower=false;
			WeaponModel repulsorWeapon=repulsor.weapons[0];
            repulsorWeapon.rate=0.8f;
			ProjectileModel repulsorProjectile=repulsorWeapon.projectile;
            repulsorProjectile.pierce=1;
            repulsorProjectile.behaviors.GetModel<TravelStraitModel>().speed*=2;
			DamageModel repulsorDamage=repulsorProjectile.behaviors.GetModel<DamageModel>();
            repulsorDamage.damage=1;
            repulsorDamage.immuneBloonProperties=(BloonProperties)8;
			mothership.behaviors=mothershipBehav.ToArray();
            SetSounds(mothership,$"{Name}-",true,true,true,true,false);
			return mothership;
        }
		public TowerModel Level2(){
			TowerModel mothership=Base(Level1().Clone<TowerModel>(),2);
			mothership.range+=7;
            mothership.behaviors.GetModel<AttackModel>().range=mothership.range;
			return mothership;
		}
		public TowerModel Level3(){
			TowerModel mothership=Base(Level2().Clone<TowerModel>(),3);
			mothership.behaviors.GetModel<AttackModel>().weapons[0].projectile.behaviors.GetModel<DamageModel>().damage+=1;
			return mothership;
		}
		public TowerModel Level4(){
			TowerModel mothership=Base(Level3().Clone<TowerModel>(),4);
			AbilityModel timeWarp=BlankAbilityModel.Clone<AbilityModel>();
            timeWarp.modelName="Time Warp";
            timeWarp.displayName=timeWarp.modelName;
            timeWarp.description="Time Warp Ability Description";
			timeWarp.icon=new($"Ui[{Name}-TimeWarpIcon]");
			timeWarp.addedViaUpgrade=$"{Name} Level {mothership.tier}";
			List<Model>timeWarpBehav=timeWarp.behaviors.ToList();
            timeWarpBehav.Add(gameModel.GetTowerFromId("SuperMonkey-040").behaviors.GetModel<AbilityModel>().behaviors.
                GetModelClone<ActivateAttackModel>());
            string s1=$"{Name}-"+Rand.Next(1,5);
			string s2=$"{Name}-"+Rand.Next(5,10);
            timeWarpBehav.Add(new CreateSoundOnAbilityModel($"{Name}-TimeWarp",null,new(s1,new(s1)),new(s2,new(s2))));
            ActivateAttackModel timeWarpActivateAttack=timeWarpBehav.GetModel<ActivateAttackModel>();
            timeWarpActivateAttack.turnOffExisting=false;
			AttackModel timeWarpAttack=gameModel.GetTowerFromId("WizardMonkey-020").behaviors.GetModelClone<AttackModel>("Wall");
            timeWarpActivateAttack.attacks[0]=timeWarpAttack;
            timeWarpAttack.name="Time Warp";
            timeWarpAttack.range=mothership.range;
			List<Model>timeWarpAttackBehav=timeWarpAttack.behaviors.ToList();
            timeWarpAttackBehav.RemoveModel<RotateToTargetModel>();
			timeWarpAttack.behaviors=timeWarpAttackBehav.ToArray();
			ProjectileModel timeWarpProjectile=timeWarpAttack.weapons[0].projectile;
			timeWarpProjectile.display=new($"{Name}-TimeWarpPrefab");
			timeWarpProjectile.behaviors.GetModel<AgeModel>().Lifespan=5;
			timeWarpProjectile.behaviors.GetModel<DisplayModel>().display=new(timeWarpProjectile.display.guidRef);
			List<Model>timeWarpProjectileBehav=timeWarpProjectile.behaviors.ToList();
            timeWarpProjectileBehav.RemoveModel<DamageModel>();
            timeWarpProjectileBehav.RemoveModel<CreateEffectOnExhaustedModel>();
			ProjectileFilterModel timeWarpProjFilter=timeWarpProjectile.behaviors.GetModel<ProjectileFilterModel>();
			List<FilterModel>timeWarpProjFilterList=timeWarpProjFilter.filters.ToList();
			timeWarpProjFilterList.Add(new FilterOutTagModel("FilterOutTagModel","Moabs",new(0)));
            timeWarpProjFilter.filters=timeWarpProjFilterList.ToArray();
            timeWarpProjectile.collisionPasses[0]=-1;
			SlowModel slowModel=gameModel.GetTowerFromId("GlueGunner-001").behaviors.GetModel<AttackModel>().weapons[0].projectile.
                behaviors.GetModelClone<SlowModel>();
			timeWarpProjectileBehav.Add(slowModel);
			timeWarpProjectile.behaviors=timeWarpProjectileBehav.ToArray();
            slowModel.mutationId="TimeWarp-Slow";
            slowModel.countGlueAchievement=false;
            slowModel.Lifespan=1;
            slowModel.overlayType="";
            slowModel.overlayLayer=0;
            slowModel.glueLevel=99999;
            slowModel.Multiplier=0.85f;
			SlowModel.SlowMutator slowMutator=slowModel.Mutator;
            slowMutator.id=slowModel.mutationId;
            slowMutator.glueLevel=slowModel.glueLevel;
            slowMutator.mutationId=slowModel.mutationId;
            slowMutator.overlayType=slowModel.overlayType;
            slowMutator.multiplier=slowModel.Multiplier;
            timeWarp.behaviors=timeWarpBehav.ToArray();
			List<Model>mothershipBehav=mothership.behaviors.ToList();
            mothershipBehav.Add(timeWarp);
			mothership.behaviors=mothershipBehav.ToArray();
			return mothership;
		}
		public TowerModel Level5(){
			TowerModel mothership=Base(Level4().Clone<TowerModel>(),5);
			WeaponModel repulsorWeapon=mothership.behaviors.GetModel<AttackModel>().weapons[0];
            repulsorWeapon.projectile.pierce+=2;
            repulsorWeapon.rate-=0.15f;
			return mothership;
		}
		public TowerModel Level6(){
			TowerModel mothership=Base(Level5().Clone<TowerModel>(),6);
			mothership.range+=8;
			Il2CppReferenceArray<Model>mothershipBehav=mothership.behaviors;
            mothershipBehav.GetModel<AttackModel>().range=mothership.range;
            mothershipBehav.GetModel<AbilityModel>().behaviors.GetModel<ActivateAttackModel>().attacks[0].range=mothership.range;
			return mothership;
		}
		public TowerModel Level7(){
			TowerModel mothership=Base(Level6().Clone<TowerModel>(),7);
			mothership.behaviors.GetModel<AttackModel>().weapons[0].projectile.behaviors.GetModel<DamageModel>().damage+=2;
			return mothership;
		}
		public TowerModel Level8(){
			TowerModel mothership=Base(Level7().Clone<TowerModel>(),8);
			AbilityModel blink=BlankAbilityModel.Clone<AbilityModel>();
			List<Model>blinkBehav=blink.behaviors.ToList();
            blinkBehav.Add(gameModel.GetTowerFromId("SuperMonkey-003").behaviors.GetModel<AbilityModel>().behaviors.
                GetModelClone<DarkshiftModel>());
			blink.behaviors=blinkBehav.ToArray();
            DarkshiftModel teleModel=blink.behaviors.GetModel<DarkshiftModel>();
            blink.modelName="Blink";
            blink.displayName=blink.modelName;
            blink.description="Blink Ability Description";
            blink.cooldown=50;
			blink.icon=new($"Ui[{Name}-BlinkIcon]");
            blink.addedViaUpgrade=$"{Name} Level {mothership.tier}";
			teleModel.disappearEffectModel.assetId=new("");
            teleModel.reappearEffectModel.assetId=new("");
			List<Model>mothershipBehav=mothership.behaviors.ToList();
            mothershipBehav.Add(blink);
			mothership.behaviors=mothershipBehav.ToArray();
			return mothership;
		}
		public TowerModel Level9(){
			TowerModel mothership=Base(Level8().Clone<TowerModel>(),9);
            Il2CppReferenceArray<Model>mothershipBehav=mothership.behaviors;
			Il2CppReferenceArray<Model>timeWarpProjBehav=mothershipBehav.GetAbility("Time Warp").behaviors.GetModel<ActivateAttackModel>().
				attacks[0].weapons[0].projectile.behaviors;
			ProjectileFilterModel filter=timeWarpProjBehav.GetModel<ProjectileFilterModel>();
			List<FilterModel>filterList=filter.filters.ToList();
			filterList.Add(filter.filters[1].Clone<FilterModel>());
            filter.filters=filterList.ToArray();
            filter.filters[1].Cast<FilterOutTagModel>().tag="ZOMG";
            filter.filters[2].Cast<FilterOutTagModel>().tag="BAD";
			SlowModel timeWarpSlow=timeWarpProjBehav.GetModel<SlowModel>();
			timeWarpSlow.multiplier=0.5f;
			timeWarpSlow.Mutator.multiplier=0.5f;
            CreateSoundOnUpgradeModel csoum=mothershipBehav.GetModel<CreateSoundOnUpgradeModel>();
            csoum.sound=new($"{Name}-Birth",new($"{Name}-Birth"));
            csoum.sound1=csoum.sound;
            csoum.sound2=csoum.sound;
            csoum.sound3=csoum.sound;
            csoum.sound4=csoum.sound;
            csoum.sound5=csoum.sound;
            csoum.sound6=csoum.sound;
            csoum.sound7=csoum.sound;
            csoum.sound8=csoum.sound;
			return mothership;
		}
		public TowerModel Level10(){
			TowerModel mothership=Base(Level9().Clone<TowerModel>(),10);
			mothership.display=new($"{Name}-Prefab");
            mothership.portrait=new($"Ui[{Name}-Portrait]");
			SetSounds(mothership,$"{Name}-",true,true,true,false,false);
			mothership.range+=50;
			List<Model>mothershipBehav=mothership.behaviors.ToList();
            mothershipBehav.RemoveModel<CreateSoundOnTowerPlaceModel>();
            Il2CppReferenceArray<Model>timeWarpBehav=mothershipBehav.GetAbility("Time Warp").behaviors;
            timeWarpBehav.GetModel<ActivateAttackModel>().attacks[0].range=mothership.range;
            CreateSoundOnAbilityModel csoam=timeWarpBehav.GetModel<CreateSoundOnAbilityModel>();
            csoam.sound=null;
            csoam.heroSound=new($"{Name}-Ability1",new($"{Name}-Ability1"));
            csoam.heroSound2=new($"{Name}-Ability2",new($"{Name}-Ability2"));
            AbilityModel blink=mothershipBehav.GetAbility("Blink");
            List<Model>blinkBehav=blink.behaviors.ToList();
            blinkBehav.Add(new CreateSoundOnAbilityModel($"{Name}-Blink",null,new($"{Name}-Blink1",new($"{Name}-Blink1")),
				new($"{Name}-Blink2",new($"{Name}-Blink2"))));
            blink.behaviors=blinkBehav.ToArray();
            mothershipBehav.GetModel<DisplayModel>().display=new(mothership.display.guidRef);
			AttackModel terminator=mothershipBehav.GetModel<AttackModel>();
            terminator.weapons[0]=gameModel.GetTowerFromId("BallOfLightTower").behaviors.GetModel<AttackModel>().weapons[0].
                Clone<WeaponModel>();
            WeaponModel terminatorWeapon=terminator.weapons[0];
            terminator.range=mothership.range;
            terminator.addsToSharedGrid=false;
            terminatorWeapon.rate=1;
            terminatorWeapon.projectile.behaviors.GetModel<DamageModel>().damage=20;
			(int x,int y)[]Spread={
				(10,0),(5,9),(-5,9),(-10,0),(-5,-9),(5,-9)
			};
			List<WeaponModel>terminatorWeaponList=terminator.weapons.ToList();
            for(int i=0;i<5;i++){
				WeaponModel wep=terminatorWeapon.Clone<WeaponModel>();
				wep.ejectX=Spread[i].x;
				wep.ejectY=Spread[i].y;
                terminatorWeaponList.Add(wep);
            }
			terminator.weapons=terminatorWeaponList.ToArray();
            mothership.behaviors=mothershipBehav.ToArray();
			return mothership;
		}
		public TowerModel Level11(){
			TowerModel mothership=Base(Level10().Clone<TowerModel>(),11);
			AbilityModel blink=mothership.behaviors.GetAbility("Blink");
            blink.behaviors.GetModel<DarkshiftModel>().restrictToTowerRadius=false;
            blink.cooldown-=15;
			return mothership;
		}
		public TowerModel Level12(){
			TowerModel mothership=Base(Level11().Clone<TowerModel>(),12);
			ProjectileModel timeWarpProj=mothership.behaviors.GetAbility("Time Warp").behaviors.GetModel<ActivateAttackModel>().
                attacks[0].weapons[0].projectile;
            timeWarpProj.radius+=10;
			Il2CppReferenceArray<Model>timeWarpProjBehav=timeWarpProj.behaviors;
            timeWarpProjBehav.GetModel<AgeModel>().lifespan+=10;
            timeWarpProjBehav.GetModel<DisplayModel>().scale=1.5f;
			return mothership;
		}
		public TowerModel Level13(){
			TowerModel mothership=Base(Level12().Clone<TowerModel>(),13);
			foreach(WeaponModel weaponModel in mothership.behaviors.GetModel<AttackModel>().weapons){
                weaponModel.rate-=0.2f;
            }
			return mothership;
		}
		public TowerModel Level14(){
			TowerModel mothership=Base(Level13().Clone<TowerModel>(),14);
			mothership.range+=15;
			Il2CppReferenceArray<Model>mothershipBehav=mothership.behaviors;
            mothershipBehav.GetAbility("Time Warp").behaviors.GetModel<ActivateAttackModel>().attacks[0].range=mothership.range;
            mothershipBehav.GetModel<AttackModel>().range=mothership.range;
			return mothership;
		}
		public TowerModel Level15(){
			TowerModel mothership=Base(Level14().Clone<TowerModel>(),15);
			AttackModel terminator=mothership.behaviors.GetModel<AttackModel>();
            terminator.behaviors.GetModel<AttackFilterModel>().filters[0].Cast<FilterInvisibleModel>().isActive=false;
            foreach(WeaponModel weapon in terminator.weapons){
				ProjectileModel proj=weapon.projectile;
                proj.filters[0].Cast<FilterInvisibleModel>().isActive=false;
            	proj.behaviors.GetModel<ProjectileFilterModel>().filters[0].Cast<FilterInvisibleModel>().isActive=false;
            }
			return mothership;
		}
		public TowerModel Level16(){
			TowerModel mothership=Base(Level15().Clone<TowerModel>(),16);
			AttackModel destroyerWarp=CreateTowerAttackModel.Clone<AttackModel>();
            destroyerWarp.name="DestroyerWarpIn1";
            destroyerWarp.range=mothership.range;
			WeaponModel destroyerWarpWeapon=destroyerWarp.weapons[0];
            destroyerWarpWeapon.rate=0.001f;
			ProjectileModel destroyerWarpProj=destroyerWarpWeapon.projectile;
            destroyerWarpProj.display=new("TaldarimDestroyer-WarpPrefab");
			Il2CppReferenceArray<Model>destroyerWarpProjBehav=destroyerWarpProj.behaviors;
            destroyerWarpProjBehav.GetModel<DisplayModel>().display=new(destroyerWarpProj.display.guidRef);
            destroyerWarpProjBehav.GetModel<CreateTowerModel>().tower=TowerTypes["TaldarimDestroyer"].TowerModels[0];
			AbilityModel deathFleet=BlankAbilityModel.Clone<AbilityModel>();
			deathFleet.modelName="Death Fleet";
			deathFleet.name=deathFleet.modelName;
            deathFleet.icon=new($"Ui[{Name}-DeathFleetIcon]");
            deathFleet.displayName="Summon Death Fleet";
            deathFleet.cooldown=80;
            deathFleet.addedViaUpgrade=$"{Name} Level {mothership.tier}";
			List<Model>deathFleetBehav=deathFleet.behaviors.ToList();
            deathFleetBehav.Add(gameModel.GetTowerFromId("SuperMonkey-040").behaviors.GetModel<AbilityModel>().behaviors.
                GetModelClone<ActivateAttackModel>());
            deathFleetBehav.Add(new CreateSoundOnAbilityModel($"{Name}-DeathFleet",null,new($"{Name}-Ability1",new($"{Name}-Ability2")),
                new($"{Name}-Ability2",new($"{Name}-Ability2"))));
			ActivateAttackModel deathFleetAttack=deathFleetBehav.GetModel<ActivateAttackModel>();
            deathFleetAttack.turnOffExisting=false;
            deathFleetAttack.attacks[0]=destroyerWarp;
            deathFleetAttack.lifespan=0.1f;
            deathFleetAttack.isOneShot=false;
			deathFleet.behaviors=deathFleetBehav.ToArray();
			List<Model>mothershipBehav=mothership.behaviors.ToList();
            mothershipBehav.Add(deathFleet);
			mothership.behaviors=mothershipBehav.ToArray();
			return mothership;
		}
		public TowerModel Level17(){
			TowerModel mothership=Base(Level16().Clone<TowerModel>(),17);
			mothership.behaviors.GetAbility("Time Warp").cooldown-=20;
			return mothership;
		}
		public TowerModel Level18(){
			TowerModel mothership=Base(Level17().Clone<TowerModel>(),18);
			Il2CppReferenceArray<Model>mothershipBehav=mothership.behaviors;
			foreach(var weapon in mothershipBehav.GetModel<AttackModel>().weapons){
                weapon.projectile.behaviors.GetModel<DamageModel>().immuneBloonProperties=0;
            }
			ProjectileModel timeWarpProj=mothershipBehav.GetAbility("Time Warp").behaviors.GetModel<ActivateAttackModel>().
                attacks[0].weapons[0].projectile;
            List<Model>timeWarpProjBehav=timeWarpProj.behaviors.ToList();
			timeWarpProjBehav.RemoveModel<ProjectileFilterModel>();
			timeWarpProj.behaviors=timeWarpProjBehav.ToArray();
			return mothership;
		}
		public TowerModel Level19(){
			TowerModel mothership=Base(Level18().Clone<TowerModel>(),19);
			mothership.behaviors.GetAbility("Death Fleet").behaviors.GetModel<ActivateAttackModel>().attacks[0].weapons[0].
                rate=0.0125f;
			return mothership;
		}
		public TowerModel Level20(){
			TowerModel mothership=Base(Level19().Clone<TowerModel>(),20);
			mothership.display=new($"{Name}-FathershipPrefab");
			mothership.upgrades=new(0);
            mothership.portrait=new($"Ui[{Name}-FathershipPortrait]");
			AttackModel carrierWarp=CreateTowerAttackModel.Clone<AttackModel>();
            carrierWarp.name="CarrierWarpIn";
            carrierWarp.range=mothership.range;
			WeaponModel carrierWarpWeapon=carrierWarp.weapons[0];
            carrierWarpWeapon.rate=0.001f;
			ProjectileModel carrierWarpProj=carrierWarpWeapon.projectile;
			carrierWarpProj.display=new("TaldarimCarrier-WarpPrefab");
			Il2CppReferenceArray<Model>carrierWarpProjBehav=carrierWarpProj.behaviors;
			carrierWarpProjBehav.GetModel<DisplayModel>().display=new(carrierWarpProj.display.guidRef);
			TowerModel carrierTower=TowerTypes["TaldarimCarrier"].TowerModels[0];
            carrierWarpProjBehav.GetModel<CreateTowerModel>().tower=carrierTower;
			AttackModel phoenixWarp=CreateTowerAttackModel.Clone<AttackModel>();
            phoenixWarp.name="PhoenixWarpIn";
            phoenixWarp.range=mothership.range;
			WeaponModel phoenixWarpWeapon=phoenixWarp.weapons[0];
            phoenixWarpWeapon.rate=0.001f;
			ProjectileModel phoenixWarpProj=phoenixWarpWeapon.projectile;
			phoenixWarpProj.display=new("TaldarimPhoenix-WarpPrefab");
			Il2CppReferenceArray<Model>phoenixWarpProjBehav=phoenixWarpProj.behaviors;
			phoenixWarpProjBehav.GetModel<DisplayModel>().display=new(phoenixWarpProj.display.guidRef);
            phoenixWarpProjBehav.GetModel<CreateTowerModel>().tower=TowerTypes["TaldarimPhoenix"].TowerModels[0];
			List<Model>mothershipBehav=mothership.behaviors.ToList();
			AbilityModel deathFleet=mothershipBehav.GetAbility("Death Fleet");
            deathFleet.cooldown-=30;
			ActivateAttackModel deathFleetAttack=deathFleet.behaviors.GetModel<ActivateAttackModel>();
			List<AttackModel>deathFleetAttackList=deathFleetAttack.attacks.ToList();
			deathFleetAttackList[0].weapons[0].name="DestroyerWarpIn2";
            deathFleetAttackList.Add(carrierWarp);
            deathFleetAttackList.Add(phoenixWarp);
			deathFleetAttack.attacks=deathFleetAttackList.ToArray();
			AttackModel timeWarp=mothershipBehav.GetAbility("Time Warp").behaviors.GetModel<ActivateAttackModel>().attacks[0];
            timeWarp.weapons[0].rate=14;
            timeWarp.weapons[0].projectile.radius*=2;
            timeWarp.weapons[0].projectile.behaviors.GetModel<DisplayModel>().scale*=2;
            foreach(var weapon in mothershipBehav.GetModel<AttackModel>().weapons){
                weapon.rate-=0.2f;
                weapon.projectile.behaviors.GetModel<DamageModel>().damage*=1.5f;
            }
			mothershipBehav.RemoveModel("Time Warp");
            mothershipBehav.Add(timeWarp);
            mothershipBehav.Add(carrierTower.behaviors.GetModelClone<AttackModel>());
            mothershipBehav.GetAbility("Blink").cooldown-=10;
			mothership.behaviors=mothershipBehav.ToArray();
			return mothership;
		}
		public override bool PreAttack(Weapon weapon){
			AttackModel model=weapon.attack.attackModel;
			if(model.name.Contains("WarpIn")){
				MothershipCom com=weapon.attack.tower.Node.graphic.GetComponent<MothershipCom>();
				string name=model.name;
				if(com.UnitsSpawned[name]<com.Units[name]){
					com.UnitsSpawned[name]+=1;
					return true;
				}
				return false;
			}
			return true;
        }
        public override bool Ability(string ability,Tower tower){
            PlayAnimation(tower.Node.graphic.GetComponent<Animator>(),"Ability",0);
			if(ability=="AbilityModel_Death Fleet"){
				MothershipCom com=tower.Node.graphic.GetComponent<MothershipCom>();
				foreach(string key in com.UnitsSpawned.Keys){
					com.UnitsSpawned[key]=0;
				}
			}
			return true;
        }
	}
}
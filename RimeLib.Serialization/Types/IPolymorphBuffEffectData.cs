///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// PolymorphBuffEffectData, declared in PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IPolymorphBuffEffectData :
		IBuffEffectData
	{
		/// <summary>
		/// The type of PolymorphBuffEffectData.Template, which differs between games.
		/// </summary>
		/// <remarks>
		/// ICharacterSpawnTemplateData?: 'CharacterSpawnTemplateData' from PVZGW2.<br/>
		/// IPVZCharacterSpawnTemplateData?: 'PVZCharacterSpawnTemplateData' from PVZGW3.<br/>
		/// </remarks>
		public union TemplateUnion(ICharacterSpawnTemplateData?, IPVZCharacterSpawnTemplateData?);

		/// <remarks>
		/// Character: 'PVZCharacterBlueprint' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IPVZCharacterBlueprint? Character
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Template: 'CharacterSpawnTemplateData' in PVZGW2, 'PVZCharacterSpawnTemplateData' in PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		TemplateUnion Template
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeAsPolymorph: 'Float32' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: 10.0 in PVZGW2.<br/>
		/// </remarks>
		float TimeAsPolymorph
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageTakenAsPolymorph: 'Float32' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: 0.0 in PVZGW2.<br/>
		/// </remarks>
		float DamageTakenAsPolymorph
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnPolymorphMaxHealthOption: 'OnPolymorphMaxHealthOptions' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		OnPolymorphMaxHealthOptions OnPolymorphMaxHealthOption
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnPolymorphHealthOption: 'OnPolymorphHealthOptions' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		OnPolymorphHealthOptions OnPolymorphHealthOption
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnUnPolymorphHealthOption: 'OnUnPolymorphHealthOptions' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		OnUnPolymorphHealthOptions OnUnPolymorphHealthOption
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TeamIdOverride: 'TeamId' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0 in PVZGW3.<br/>
		/// </remarks>
		TeamId TeamIdOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShowPrimaryCharacterOnPolyDeath: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: true in PVZGW3.<br/>
		/// </remarks>
		bool ShowPrimaryCharacterOnPolyDeath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

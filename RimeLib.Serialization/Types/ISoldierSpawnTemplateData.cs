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
	/// SoldierSpawnTemplateData, declared in MOHW, NFS12, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: Class in MOHW, NFS12, Venice.<br/>
	/// </remarks>
	public interface ISoldierSpawnTemplateData :
		IAsset
	{
		/// <summary>
		/// The type of SoldierSpawnTemplateData.CustomizeSoldierData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// ICustomizeSoldierData?: 'CustomizeSoldierData' from NFS12, Venice.<br/>
		/// </remarks>
		public union CustomizeSoldierDataUnion(IDataContainer?, ICustomizeSoldierData?);

		/// <summary>
		/// The type of SoldierSpawnTemplateData.Sensing, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// IGameSensingTemplateData?: 'GameSensingTemplateData' from NFS12, Venice.<br/>
		/// </remarks>
		public union SensingUnion(IDataContainer?, IGameSensingTemplateData?);

		/// <summary>
		/// The type of SoldierSpawnTemplateData.Behaviour, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// IGameBehaviourTemplateData?: 'GameBehaviourTemplateData' from NFS12, Venice.<br/>
		/// </remarks>
		public union BehaviourUnion(IDataContainer?, IGameBehaviourTemplateData?);

		/// <remarks>
		/// CustomizeSoldierData: 'DataContainer' in MOHW, 'CustomizeSoldierData' in NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		CustomizeSoldierDataUnion CustomizeSoldierData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CustomizeWeaponLoadoutData: 'DataContainer' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IDataContainer? CustomizeWeaponLoadoutData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowNoWeapon: 'Boolean' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		bool AllowNoWeapon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Sensing: 'DataContainer' in MOHW, 'GameSensingTemplateData' in NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		SensingUnion Sensing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Behaviour: 'DataContainer' in MOHW, 'GameBehaviourTemplateData' in NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		BehaviourUnion Behaviour
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpeedSettings: 'DataContainer' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IDataContainer? SpeedSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimationTemplate: 'AnimationSpawnTemplate' in NFS12, Venice.<br/>
		/// Flags: none in NFS12, Venice.<br/>
		/// </remarks>
		IAnimationSpawnTemplate? AnimationTemplate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VoiceOverLabels: 'VoiceOverLabel[]' in NFS12, Venice.<br/>
		/// Flags: none in NFS12, Venice.<br/>
		/// </remarks>
		IList<IVoiceOverLabel?> VoiceOverLabels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

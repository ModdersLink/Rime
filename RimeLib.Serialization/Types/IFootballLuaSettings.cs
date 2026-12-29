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
	/// FootballLuaSettings, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IFootballLuaSettings :
		ISystemSettings
	{
		/// <summary>
		/// The type of FootballLuaSettings.StrandHairQualitySetting, which differs between games.
		/// </summary>
		/// <remarks>
		/// StrandHairQuality: 'StrandHairQuality' from Madden25.<br/>
		/// QualityLevel: 'QualityLevel' from Madden26.<br/>
		/// </remarks>
		public union StrandHairQualitySettingUnion(StrandHairQuality, QualityLevel);

		/// <remarks>
		/// LuaChannelDebugName: 'CString' in Madden25, Madden26.<br/>
		/// Flags: LayoutImmutable in Madden25, none in Madden26.<br/>
		/// </remarks>
		string LuaChannelDebugName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultScript: 'CString' in Madden25, Madden26.<br/>
		/// Flags: LayoutImmutable in Madden25, none in Madden26.<br/>
		/// </remarks>
		string DefaultScript
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LuaContextCount: 'Int32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// </remarks>
		int LuaContextCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExecutionContextType: 'FootballLuaExecutionContextTypes' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// </remarks>
		FootballLuaExecutionContextTypes ExecutionContextType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StrandHairQualitySetting: 'StrandHairQuality' in Madden25, 'QualityLevel' in Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// </remarks>
		StrandHairQualitySettingUnion StrandHairQualitySetting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LuaChannelDebugType: 'UInt16' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// </remarks>
		ushort LuaChannelDebugType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxConcurrentComposites: 'UInt16' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// </remarks>
		ushort MaxConcurrentComposites
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseConvergedScripts: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// </remarks>
		bool UseConvergedScripts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReloadCharacterWhenScriptsReload: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// </remarks>
		bool ReloadCharacterWhenScriptsReload
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PartManagerGlobalIdentifier: 'CString' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		string PartManagerGlobalIdentifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StrandHairQualityPropertiesHigh: 'StrandHairQualityProperties' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// </remarks>
		IStrandHairQualityProperties StrandHairQualityPropertiesHigh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StrandHairQualityPropertiesMedium: 'StrandHairQualityProperties' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// </remarks>
		IStrandHairQualityProperties StrandHairQualityPropertiesMedium
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StrandHairQualityPropertiesLow: 'StrandHairQualityProperties' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// </remarks>
		IStrandHairQualityProperties StrandHairQualityPropertiesLow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StrandHairQualityPropertiesUltra: 'StrandHairQualityProperties' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// </remarks>
		IStrandHairQualityProperties StrandHairQualityPropertiesUltra
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxLuaContextPerGroup: 'Int32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// </remarks>
		int MaxLuaContextPerGroup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxLuaContextGroups: 'Int32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// </remarks>
		int MaxLuaContextGroups
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PushFloatArrayForVector: 'Boolean' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// </remarks>
		bool PushFloatArrayForVector
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseDataObjectForAsset: 'Boolean' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// </remarks>
		bool UseDataObjectForAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AugmentDataObjectWithTable: 'Boolean' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// </remarks>
		bool AugmentDataObjectWithTable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TrackMaterialChanges: 'Boolean' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// </remarks>
		bool TrackMaterialChanges
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

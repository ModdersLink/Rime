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
	/// RimeLayerEntityData, declared in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IRimeLayerEntityData :
		IEntityData,
		IUIElementLayerEntityData
	{
		/// <remarks>
		/// InclusionSettings: 'RimeLayerInclusionSettings' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Default: { CustomInclusionCritera: null, IncludeOnPlatform: { Ios: true, Default: true, Stadia: true, Osx: true, Xb1: true, Ps5: true, Xbsx: true, Nx: true, Ps4: true, Android: true, Linux: true }, IsCoopLayer: true, IsSingleplayerLayer: true, IsMultiplayerLayer: true, IsNotCoopLayer: true } in Beyond, Excalibur, Kingston, { CustomInclusionCritera: null, IncludeOnPlatform: { Ios: true, Linux: true, Default: true, Xbsx: true, Android: true, Nx: true, Osx: true, Ps4: true, Xb1: true, Ps5: true, Sprout: true }, IsCoopLayer: true, IsMultiplayerLayer: true, IsNotCoopLayer: true, IsSingleplayerLayer: true } in Dingo, { CustomInclusionCritera: null, IncludeOnPlatform: { Ios: true, Linux: true, Osx: true, Ps5: true, Nx: true, Default: true, Android: true, Xb1: true, Sprout: true, Ps4: true, Xbsx: true }, IsCoopLayer: true, IsNotCoopLayer: true, IsSingleplayerLayer: true, IsMultiplayerLayer: true } in Dingo_1.0.32.5, { CustomInclusionCritera: null, IncludeOnPlatform: { Default: true, Ios: true, Ps5: true, Nx: true, Ps4: true, Xbsx: true, Linux: true, Xb1: true, Android: true, Osx: true }, IsCoopLayer: true, IsSingleplayerLayer: true, IsMultiplayerLayer: true, IsNotCoopLayer: true } in FC25, Madden25, { CustomInclusionCritera: null, IncludeOnPlatform: { Ios: true, Default: true, Xbsx: true, Osx: true, Xb1: true, Ps5: true, Sprout: true, Nx: true, Ps4: true, Android: true, Linux: true }, IsCoopLayer: true, IsSingleplayerLayer: true, IsMultiplayerLayer: true, IsNotCoopLayer: true } in FC26, { CustomInclusionCritera: null, IncludeOnPlatform: { Xb1: true, Ios: true, Ps5: true, Default: true, Xbsx: true, Linux: true, Sprout: true, Android: true, Nx: true, Ps4: true, Osx: true }, IsSingleplayerLayer: true, IsNotCoopLayer: true, IsMultiplayerLayer: true, IsCoopLayer: true } in Glacier, { CustomInclusionCritera: null, IncludeOnPlatform: { Ios: true, Nx: true, Default: true, Stadia: true, Android: true, Ps5: true, Xbsx: true, Osx: true, Ps4: true, Linux: true, Xb1: true }, IsCoopLayer: true, IsMultiplayerLayer: true, IsNotCoopLayer: true, IsSingleplayerLayer: true } in Morrison, { CustomInclusionCritera: null, IsSingleplayerLayer: true, IsMultiplayerLayer: true, IsCoopLayer: true, IsNotCoopLayer: true } in PVZGW3, { CustomInclusionCritera: null, IsCoopLayer: true, IsMultiplayerLayer: true, IsNotCoopLayer: true, IsSingleplayerLayer: true } in Roboto, { CustomInclusionCritera: null, IsNotCoopLayer: true, IsSingleplayerLayer: true, IsMultiplayerLayer: true, IsCoopLayer: true } in Talladega.<br/>
		/// </remarks>
		new IRimeLayerInclusionSettings InclusionSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Elements: 'GameObjectData[]' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		new IList<IGameObjectData?> Elements
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Visible: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		new bool Visible
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

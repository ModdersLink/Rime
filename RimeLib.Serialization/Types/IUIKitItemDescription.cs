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
	/// UIKitItemDescription, declared in Casablanca, Havana, MOHW, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Havana, MOHW, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IUIKitItemDescription :
		IUIGenericUnlockMetaData,
		IUICommonItemDescription,
		IUIItemDescription
	{
		/// <remarks>
		/// PingMarkerSid: 'LocalizedStringId' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		ILocalizedStringId? PingMarkerSid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnlockName: 'CString' in Havana, MOHW, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in Havana, MOHW, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// Default: "" in Havana, MOHW, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		string UnlockName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HudIcon: 'UIHudIcon' in Havana, MOHW, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, none in MOHW, Venice.<br/>
		/// Default: 0 in Havana, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		UIHudIcon HudIcon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HiddenInProgression: 'Boolean' in Havana, MOHW, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, MOHW, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// Default: false in Havana, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		bool HiddenInProgression
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NotExplicitelySelectable: 'Boolean' in Havana, MOHW, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, MOHW, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// Default: false in Havana, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		bool NotExplicitelySelectable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseCamoShader: 'Boolean' in Havana, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Tunguska, Warsaw.<br/>
		/// Default: false in Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool UseCamoShader
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CamoAdaptiveColors: 'Boolean' in Havana, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Tunguska, Warsaw.<br/>
		/// Default: false in Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool CamoAdaptiveColors
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CamoBackground: 'Vec4' in Havana, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Havana, Tunguska, Warsaw.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } in Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		IVec4 CamoBackground
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CamoColor1: 'Vec4' in Havana, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Havana, Tunguska, Warsaw.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } in Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		IVec4 CamoColor1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CamoColor2: 'Vec4' in Havana, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Havana, Tunguska, Warsaw.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } in Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		IVec4 CamoColor2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CamoColor3: 'Vec4' in Havana, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Havana, Tunguska, Warsaw.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } in Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		IVec4 CamoColor3
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsEditable: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: false in Havana.<br/>
		/// </remarks>
		bool IsEditable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsMetallic: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: false in Havana.<br/>
		/// </remarks>
		bool IsMetallic
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowCamoBackground: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: true in Havana.<br/>
		/// </remarks>
		bool AllowCamoBackground
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowCamoColor1: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: true in Havana.<br/>
		/// </remarks>
		bool AllowCamoColor1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowCamoColor2: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: true in Havana.<br/>
		/// </remarks>
		bool AllowCamoColor2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowCamoColor3: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: true in Havana.<br/>
		/// </remarks>
		bool AllowCamoColor3
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Name: 'CString' in MOHW, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in MOHW, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// Default: "" in MOHW, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		new string Name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Description: 'CString' in MOHW, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in MOHW, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// Default: "" in MOHW, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		new string Description
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Category: 'CString' in MOHW, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in MOHW, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// Default: "" in MOHW, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		new string Category
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IconId: 'CString' in MOHW.<br/>
		/// Flags: LayoutImmutable in MOHW.<br/>
		/// Default: "" in MOHW.<br/>
		/// </remarks>
		string IconId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PatchIconTexturePaths: 'CString[]' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IList<string> PatchIconTexturePaths
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TexturePath: 'CString' in MOHW, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in MOHW, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// Default: "" in MOHW, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		new string TexturePath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IconTexturePath: 'CString' in MOHW, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in MOHW, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// Default: "" in MOHW, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		new string IconTexturePath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SmallIconTexturePath: 'CString' in MOHW.<br/>
		/// Flags: LayoutImmutable in MOHW.<br/>
		/// Default: "" in MOHW.<br/>
		/// </remarks>
		string SmallIconTexturePath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnlockTexturePath: 'CString' in MOHW, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in MOHW, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// Default: "" in MOHW, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		new string UnlockTexturePath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClassAbility: 'ClassAbilityType' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		ClassAbilityType ClassAbility
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AbilityDesc: 'CString' in MOHW.<br/>
		/// Flags: LayoutImmutable in MOHW.<br/>
		/// Default: "" in MOHW.<br/>
		/// </remarks>
		string AbilityDesc
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GrenadeDesc: 'CString' in MOHW.<br/>
		/// Flags: LayoutImmutable in MOHW.<br/>
		/// Default: "" in MOHW.<br/>
		/// </remarks>
		string GrenadeDesc
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponDesc: 'CString' in MOHW.<br/>
		/// Flags: LayoutImmutable in MOHW.<br/>
		/// Default: "" in MOHW.<br/>
		/// </remarks>
		string WeaponDesc
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RarenessLevel: 'RarenessLevel' in PVZGW1, PVZGW2, PVZGW3, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3, Warsaw.<br/>
		/// Default: 1000 in PVZGW1, PVZGW2, PVZGW3, 0 in Warsaw.<br/>
		/// </remarks>
		new RarenessLevel RarenessLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TeamId: 'Int32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		int TeamId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Image: 'TextureAsset' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		ITextureAsset? Image
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Icon: 'TextureAsset' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		ITextureAsset? Icon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BaseName: 'CString' in Tunguska.<br/>
		/// Flags: LayoutImmutable in Tunguska.<br/>
		/// Default: "" in Tunguska.<br/>
		/// </remarks>
		string BaseName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasComparableStats: 'Boolean' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: true in Tunguska.<br/>
		/// </remarks>
		bool HasComparableStats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

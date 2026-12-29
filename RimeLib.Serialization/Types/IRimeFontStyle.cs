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
	/// RimeFontStyle, declared in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IRimeFontStyle :
		IRimeFontStyleBase
	{
		/// <summary>
		/// The type of RimeFontStyle.Color, which differs between games.
		/// </summary>
		/// <remarks>
		/// IColorListValue: 'ColorListValue' from Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// IVec4: 'Vec4' from Casablanca.<br/>
		/// </remarks>
		public union ColorUnion(IColorListValue, IVec4);

		/// <remarks>
		/// Color: 'ColorListValue' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, 'Vec4' in Casablanca.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Blittable | Homogeneous | LayoutImmutable in Casablanca.<br/>
		/// Default: { RawColor: { x: 1.0, y: 1.0, z: 1.0 }, Asset: null, AccessibleAsset: null, SelectedColorId: "" } in Beyond, Excalibur, FC25, FC26, Madden25, Madden26, Talladega, { x: 1.0, y: 1.0, z: 1.0, w: 1.0 } in Casablanca, { RawColor: { x: 1.0, y: 1.0, z: 1.0 }, AccessibleAsset: null, Asset: null, SelectedColorId: "" } in Dingo, { RawColor: { X: 1.0, Y: 1.0, Z: 1.0 }, AccessibleAsset: null, SelectedColorId: "", Asset: null } in Dingo_1.0.32.5, { RawColor: { X: 1.0, Y: 1.0, Z: 1.0 }, SelectedColorId: "", Asset: null, AccessibleAsset: null } in Glacier, { RawColor: { X: 1.0, Y: 1.0, Z: 1.0 }, Asset: null, AccessibleAsset: null, SelectedColorId: "" } in Kingston, { RawColor: { x: 1.0, y: 1.0, z: 1.0 }, AccessibleAsset: null, SelectedColorId: "", Asset: null } in Morrison, { RawColor: { x: 1.0, y: 1.0, z: 1.0 }, Asset: null, AccessibleAsset: null, SelectedColorId: "00000000-0000-0000-0000-000000000000" } in PVZGW3, { RawColor: { x: 1.0, y: 1.0, z: 1.0 }, AccessibleAsset: null, Asset: null, SelectedColorId: "00000000-0000-0000-0000-000000000000" } in Roboto.<br/>
		/// </remarks>
		ColorUnion Color
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FontLookup: 'RimeFontLookup[]' in Beyond, Casablanca, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Casablanca, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		new IList<IRimeFontLookup> FontLookup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LanguageOverrides: 'RimeFontMetricsOverride[]' in Beyond, Casablanca, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Casablanca, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		new IList<IRimeFontMetricsOverride> LanguageOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LineHeight: 'Float32' in Beyond, Casablanca, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Default: 0.0 in Beyond, Casablanca, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		new float LineHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Decoration: 'RimeTextDecoration' in Beyond, Casablanca, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Default: 0 in Beyond, Casablanca, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		new RimeTextDecoration Decoration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LetterSpacing: 'Float32' in Beyond, Casablanca, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Default: 0.0 in Beyond, Casablanca, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		new float LetterSpacing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Capitalization: 'RimeTextCapitalization' in Beyond, Casablanca, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Default: 0 in Beyond, Casablanca, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		new RimeTextCapitalization Capitalization
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Alpha: 'Float32' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 1.0 in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		float Alpha
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PointSize: 'Float32' in Beyond, Casablanca, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Default: 16.0 in Beyond, Casablanca, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		new float PointSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LineHeightMode: 'RimeLineHeightMode' in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// Default: 0 in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// </remarks>
		new RimeLineHeightMode LineHeightMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// a: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 1.0 in Dingo.<br/>
		/// </remarks>
		float a
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Stretch: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 1.0 in PVZGW3.<br/>
		/// </remarks>
		float Stretch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForcePixelPerfect: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool ForcePixelPerfect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

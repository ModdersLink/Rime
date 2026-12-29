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
	/// UIImmediateModeFontConfigurationAsset, declared in Beyond, Casablanca, Contact, Excalibur, FC25, FC26, Genesis, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, Excalibur, FC25, FC26, Genesis, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IUIImmediateModeFontConfigurationAsset :
		IUIFontConfigurationAssetBase,
		IAsset
	{
		/// <remarks>
		/// FontBundles: 'UIImmediateModeFontBundle[]' in Beyond, Casablanca, Contact, Excalibur, FC25, FC26, Genesis, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, Excalibur, FC25, FC26, Genesis, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<IUIImmediateModeFontBundle> FontBundles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GlyphCacheColumnWidths: 'Int32[]' in Beyond, Excalibur, FC25, FC26, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Excalibur, FC25, FC26, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		IList<int> GlyphCacheColumnWidths
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GlyphCachePadding: 'Int32' in Beyond, Casablanca, Excalibur, FC25, FC26, Incom, Kingston, Morrison, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Excalibur, FC25, Incom, Kingston, Morrison, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in FC26.<br/>
		/// Default: 1 in Beyond, Casablanca, Excalibur, FC25, FC26, Incom, Kingston, Morrison, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		int GlyphCachePadding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GlyphCacheSize: 'Int32' in Beyond, Casablanca, Excalibur, FC25, FC26, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Excalibur, FC25, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in FC26.<br/>
		/// Default: 1024 in Beyond, Casablanca, Excalibur, FC25, FC26, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		int GlyphCacheSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FontDpi: 'Int32' in Beyond, Casablanca, Contact, Excalibur, FC25, FC26, Incom, Kingston, Morrison, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, FC25, Incom, Kingston, Morrison, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in FC26.<br/>
		/// Default: 72 in Beyond, Contact, Excalibur, FC25, FC26, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, 96 in Casablanca, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		int FontDpi
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FontDpiScale: 'Float32' in Beyond, Excalibur, FC25, FC26, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Morrison, PVZGW3, Roboto, Talladega, Blittable in FC26.<br/>
		/// Default: 1.0 in Beyond, Excalibur, FC25, FC26, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		float FontDpiScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GlyphCacheSizeLowEnd: 'Int32' in Beyond, Casablanca, Excalibur, FC25, FC26, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Excalibur, FC25, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in FC26.<br/>
		/// Default: 256 in Beyond, Casablanca, Excalibur, FC25, FC26, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		int GlyphCacheSizeLowEnd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoHinting: 'Boolean' in Beyond, Casablanca, Excalibur, FC25, FC26, Incom, Kingston, Morrison, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Excalibur, FC25, Incom, Kingston, Morrison, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in FC26.<br/>
		/// Default: false in Beyond, Excalibur, FC25, FC26, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, true in Casablanca, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool AutoHinting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GlyphGeometryPadding: 'Float32' in Casablanca, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float GlyphGeometryPadding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GlyphCachePremultipliedAlpha: 'Boolean' in Casablanca, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: true in Casablanca, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool GlyphCachePremultipliedAlpha
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

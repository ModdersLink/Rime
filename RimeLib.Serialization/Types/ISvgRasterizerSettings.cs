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
	/// SvgRasterizerSettings, declared in Beyond, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden26, Morrison.<br/>
	/// </remarks>
	public interface ISvgRasterizerSettings :
		ISystemSettings
	{
		/// <remarks>
		/// DefaultCompression: 'SvgRasterizeCompression' in Beyond, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Kingston, Morrison, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 2 in Beyond, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden26, Morrison.<br/>
		/// </remarks>
		SvgRasterizeCompression DefaultCompression
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SVGRasterSizeWarningLimit: 'Vec2' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { x: 2160.0, y: 2160.0 } in Dingo, { X: 2160.0, Y: 2160.0 } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IVec2 SVGRasterSizeWarningLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxSvgRasterSize: 'Vec2' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { x: 4096.0, y: 4096.0 } in Dingo, { X: 4096.0, Y: 4096.0 } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IVec2 MaxSvgRasterSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxImmediateRasterSize: 'Vec2' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { x: 64.0, y: 64.0 } in Dingo, { X: 64.0, Y: 64.0 } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IVec2 MaxImmediateRasterSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

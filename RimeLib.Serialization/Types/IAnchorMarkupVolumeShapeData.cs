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
	/// AnchorMarkupVolumeShapeData, declared in Beyond, Glacier, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier, Morrison.<br/>
	/// </remarks>
	public interface IAnchorMarkupVolumeShapeData :
		IVolumeVectorShapeData
	{
		/// <remarks>
		/// AnchorTags: 'UInt64[]' in Beyond, Glacier, Morrison.<br/>
		/// Flags: none in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		IList<ulong> AnchorTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsExclusionVolume: 'Boolean' in Beyond, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Blittable in Glacier.<br/>
		/// Default: false in Beyond, Glacier.<br/>
		/// </remarks>
		bool IsExclusionVolume
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoRegister: 'Boolean' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: true in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		bool AutoRegister
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

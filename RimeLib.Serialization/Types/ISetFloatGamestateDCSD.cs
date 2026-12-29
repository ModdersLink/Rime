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
	/// SetFloatGamestateDCSD, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface ISetFloatGamestateDCSD :
		IDynamicContentExtraSpawnData
	{
		/// <remarks>
		/// FloatGamestate: 'AntRef' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Beyond.<br/>
		/// </remarks>
		IAntRef FloatGamestate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Value: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0.0 in Beyond.<br/>
		/// </remarks>
		float Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

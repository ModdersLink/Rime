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
	/// FifaSurfacePack, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC26.<br/>
	/// </remarks>
	public interface IFifaSurfacePack
	{
		/// <remarks>
		/// Blends: 'FifaShapeBlendPair[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<IFifaShapeBlendPair> Blends
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SurfaceID: 'UInt32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		uint SurfaceID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

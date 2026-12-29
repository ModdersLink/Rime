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
	/// FluidLocalRefinementDynamicParameters, declared in Beyond, Madden25, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Beyond, Madden25, Morrison.<br/>
	/// </remarks>
	public interface IFluidLocalRefinementDynamicParameters
	{
		/// <remarks>
		/// CornerOnParentGrid: 'FluidSignedGridCoordinate' in Beyond, Madden25, Morrison.<br/>
		/// Flags: Blittable in Beyond, Madden25, Morrison.<br/>
		/// Default: { Z: 0, Y: 0, X: 0 } in Morrison.<br/>
		/// </remarks>
		IFluidSignedGridCoordinate CornerOnParentGrid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

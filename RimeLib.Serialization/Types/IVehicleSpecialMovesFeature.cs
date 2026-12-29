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
	/// VehicleSpecialMovesFeature, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston.<br/>
	/// </remarks>
	public interface IVehicleSpecialMovesFeature :
		IAsset
	{
		/// <remarks>
		/// SpecialMoves: 'SpecialMoveFeature[]' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IList<ISpecialMoveFeature> SpecialMoves
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

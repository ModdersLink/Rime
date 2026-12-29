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
	/// EliminatorGameModeAsset, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// Default of GameModeAsset.GameModeType: 11 in Excalibur.<br/>
	/// Default of GameModeAsset.DisplayEventType: 3 in Excalibur.<br/>
	/// </remarks>
	public interface IEliminatorGameModeAsset :
		IRaceGameModeAsset
	{
		/// <remarks>
		/// CheckpointsPerEliminationPoint: 'Int32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0 in Excalibur.<br/>
		/// </remarks>
		int CheckpointsPerEliminationPoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ElimType: 'EliminationModeElimType' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0 in Excalibur.<br/>
		/// </remarks>
		EliminationModeElimType ElimType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeBetweenEliminations: 'Float32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 30.0 in Excalibur.<br/>
		/// </remarks>
		float TimeBetweenEliminations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

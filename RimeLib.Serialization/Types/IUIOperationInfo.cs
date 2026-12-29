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
	/// UIOperationInfo, declared in Casablanca, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Tunguska.<br/>
	/// </remarks>
	public interface IUIOperationInfo :
		IDataContainer
	{
		/// <remarks>
		/// Battles: 'UIBattleInfo[]' in Casablanca, Tunguska.<br/>
		/// Flags: none in Casablanca, Tunguska.<br/>
		/// </remarks>
		IList<IUIBattleInfo> Battles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScoringMultipliers: 'OperationScoringMultipliers' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Tunguska.<br/>
		/// Default: { MajorWin: 1.0, Win: 1.0, MinorWin: 1.0, MajorLoss: 1.0, Loss: 1.0, MinorLoss: 1.0 } in Casablanca, Tunguska.<br/>
		/// </remarks>
		IOperationScoringMultipliers ScoringMultipliers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

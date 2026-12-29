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
	/// ActionStateBank, declared in Beyond, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier.<br/>
	/// </remarks>
	public interface IActionStateBank :
		IActionStateBankBase
	{
		/// <remarks>
		/// ActionStatesHashToDisable: 'UInt32[]' in Beyond, Glacier.<br/>
		/// Flags: none in Beyond, Glacier.<br/>
		/// </remarks>
		IList<uint> ActionStatesHashToDisable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActionStateBanks: 'ActionStateBank[]' in Beyond, Glacier.<br/>
		/// Flags: none in Beyond, Glacier.<br/>
		/// </remarks>
		IList<IActionStateBank?> ActionStateBanks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActionStates: 'PlannerActionState[]' in Beyond, Glacier.<br/>
		/// Flags: none in Beyond, Glacier.<br/>
		/// </remarks>
		IList<IPlannerActionState?> ActionStates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

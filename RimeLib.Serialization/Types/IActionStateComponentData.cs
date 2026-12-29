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
	/// ActionStateComponentData, declared in Beyond, Dingo, Dingo_1.0.32.5, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Glacier.<br/>
	/// </remarks>
	public interface IActionStateComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// PreviewDataGenerator: 'ActionDataGenerator[]' in Beyond, Glacier.<br/>
		/// Flags: none in Beyond, Glacier.<br/>
		/// </remarks>
		IList<IActionDataGenerator?> PreviewDataGenerator
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActionStateBank: 'ActionStateBankBase' in Beyond, Glacier.<br/>
		/// Flags: none in Beyond, Glacier.<br/>
		/// </remarks>
		IActionStateBankBase? ActionStateBank
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InterruptRules: 'ActionStateInterruptRules' in Beyond, Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IActionStateInterruptRules? InterruptRules
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HashedOutputEvents: 'UInt32[]' in Beyond, Glacier.<br/>
		/// Flags: none in Beyond, Glacier.<br/>
		/// </remarks>
		IList<uint> HashedOutputEvents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

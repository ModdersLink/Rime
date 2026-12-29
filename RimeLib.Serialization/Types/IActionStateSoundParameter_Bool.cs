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
	/// ActionStateSoundParameter_Bool, declared in Beyond, Dingo, Dingo_1.0.32.5, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Glacier.<br/>
	/// </remarks>
	public interface IActionStateSoundParameter_Bool :
		IActionStateSoundParameter
	{
		/// <summary>
		/// The type of ActionStateSoundParameter_Bool.Bool, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBoolProvider?: 'BoolProvider' from Beyond, Glacier.<br/>
		/// IActionFunctionBoolProvider: 'ActionFunctionBoolProvider' from Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union BoolUnion(IBoolProvider?, IActionFunctionBoolProvider);

		/// <remarks>
		/// Bool: 'BoolProvider' in Beyond, Glacier, 'ActionFunctionBoolProvider' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: { ExpressionValue: null, FixedValue: false } in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		BoolUnion Bool
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

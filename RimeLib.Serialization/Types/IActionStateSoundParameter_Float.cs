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
	/// ActionStateSoundParameter_Float, declared in Beyond, Dingo, Dingo_1.0.32.5, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Glacier.<br/>
	/// </remarks>
	public interface IActionStateSoundParameter_Float :
		IActionStateSoundParameter
	{
		/// <summary>
		/// The type of ActionStateSoundParameter_Float.Float, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatProvider?: 'FloatProvider' from Beyond, Glacier.<br/>
		/// IActionFunctionFloatProvider: 'ActionFunctionFloatProvider' from Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union FloatUnion(IFloatProvider?, IActionFunctionFloatProvider);

		/// <remarks>
		/// Float: 'FloatProvider' in Beyond, Glacier, 'ActionFunctionFloatProvider' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: { ExpressionValue: null, FixedValue: 0.0 } in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		FloatUnion Float
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

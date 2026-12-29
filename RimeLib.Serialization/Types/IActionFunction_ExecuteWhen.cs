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
	/// ActionFunction_ExecuteWhen, declared in Beyond, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier.<br/>
	/// </remarks>
	public interface IActionFunction_ExecuteWhen :
		IActionFunction
	{
		/// <remarks>
		/// Condition: 'BoolProvider' in Beyond, Glacier.<br/>
		/// Flags: none in Beyond, Glacier.<br/>
		/// </remarks>
		IBoolProvider? Condition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Events: 'ActionFunctionEvent[]' in Beyond, Glacier.<br/>
		/// Flags: none in Beyond, Glacier.<br/>
		/// </remarks>
		IList<IActionFunctionEvent?> Events
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x4819293e: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool _field_0x4819293e
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

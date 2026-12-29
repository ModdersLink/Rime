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
	/// BT_RunAction, declared in Beyond, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier.<br/>
	/// </remarks>
	public interface IBT_RunAction :
		IBTTaskFunc,
		IBTTaskNode
	{
		/// <remarks>
		/// ActionFunction: 'ActionFunction' in Beyond, Glacier.<br/>
		/// Flags: none in Beyond, Glacier.<br/>
		/// </remarks>
		IActionFunction? ActionFunction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DataGenerator: 'ActionDataGenerator[]' in Beyond, Glacier.<br/>
		/// Flags: none in Beyond, Glacier.<br/>
		/// </remarks>
		IList<IActionDataGenerator?> DataGenerator
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AssertOnDataGeneration: 'Boolean' in Beyond, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Blittable in Glacier.<br/>
		/// Default: false in Beyond, Glacier.<br/>
		/// </remarks>
		bool AssertOnDataGeneration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

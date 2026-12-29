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
	/// MEMantleConfiguration, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// Default of BWMantleConfiguration.ForwardInputAction: -1066980782 in Contact.<br/>
	/// Default of BWMantleConfiguration.StrafeInputAction: -1066980781 in Contact.<br/>
	/// </remarks>
	public interface IMEMantleConfiguration :
		IBWMantleConfiguration
	{
		/// <remarks>
		/// MantleInputConditions: 'BoolProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBoolProvider? MantleInputConditions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

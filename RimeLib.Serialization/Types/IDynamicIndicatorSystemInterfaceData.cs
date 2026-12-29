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
	/// DynamicIndicatorSystemInterfaceData, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IDynamicIndicatorSystemInterfaceData :
		IEntityData
	{
		/// <remarks>
		/// Commands: 'DynamicIndicatorCommandList' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IDynamicIndicatorCommandList? Commands
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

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
	/// BoolProvider_IsAI, declared in Beyond, Contact, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Glacier.<br/>
	/// </remarks>
	public interface IBoolProvider_IsAI :
		IBoolProvider,
		IMEBoolProvider
	{
		/// <remarks>
		/// Who: 'EntityProvider' in Beyond, Contact, Glacier.<br/>
		/// Flags: none in Beyond, Contact, Glacier.<br/>
		/// </remarks>
		IEntityProvider? Who
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

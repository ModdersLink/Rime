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
	/// BWCSMAction_ServerDepletableBase, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IBWCSMAction_ServerDepletableBase :
		IBWCSMAction
	{
		/// <remarks>
		/// Entity: 'EntityProvider' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IEntityProvider? Entity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DepletableKey: 'DepletableKey' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// </remarks>
		IDepletableKey DepletableKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

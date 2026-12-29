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
	/// InterfacingProxyData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IInterfacingProxyData :
		IEntityData
	{
		/// <remarks>
		/// MenuName: 'CString' in Contact.<br/>
		/// Flags: LayoutImmutable in Contact.<br/>
		/// Default: "" in Contact.<br/>
		/// </remarks>
		string MenuName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AvailableCommands: 'CString[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<string> AvailableCommands
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

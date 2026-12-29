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
	/// ConsoleCommandWithParamsEntityData, declared in Genesis, Jupiter, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Jupiter, Roboto.<br/>
	/// </remarks>
	public interface IConsoleCommandWithParamsEntityData :
		IEntityData
	{
		/// <remarks>
		/// Realm: 'Realm' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 0 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CommandName: 'CString' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: "" in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		string CommandName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Args: 'ConsoleArgType[]' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: none in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		IList<ConsoleArgType> Args
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

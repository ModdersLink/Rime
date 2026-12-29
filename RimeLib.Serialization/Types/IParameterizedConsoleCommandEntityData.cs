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
	/// ParameterizedConsoleCommandEntityData, declared in Casablanca, Genesis, Glacier, Kingston, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Genesis, Glacier, Kingston, Roboto.<br/>
	/// </remarks>
	public interface IParameterizedConsoleCommandEntityData :
		IEntityData
	{
		/// <remarks>
		/// Command: 'CString' in Casablanca, Genesis, Glacier, Kingston, Roboto.<br/>
		/// Flags: LayoutImmutable in Casablanca, Genesis, Kingston, Roboto, none in Glacier.<br/>
		/// Default: "" in Casablanca, Genesis, Glacier, Kingston, Roboto.<br/>
		/// </remarks>
		string Command
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in Casablanca, Genesis, Glacier, Kingston, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Genesis, Kingston, Roboto, Blittable in Glacier.<br/>
		/// Default: 1 in Casablanca, Genesis, Glacier, Kingston, Roboto.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

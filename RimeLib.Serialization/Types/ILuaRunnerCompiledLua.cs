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
	/// LuaRunnerCompiledLua, declared in Beyond, Casablanca, Contact, DAI, FC25, FC26, Glacier, Havana, Incom, Pamplona, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, FC25, FC26, Glacier, Havana, Incom, Pamplona, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface ILuaRunnerCompiledLua :
		IAsset
	{
		/// <remarks>
		/// CompiledLuaResource: 'ResourceRef' in Beyond, Casablanca, Contact, DAI, FC25, FC26, Glacier, Havana, Incom, Pamplona, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, Contact, DAI, FC25, Havana, Incom, Pamplona, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, none in FC26, Glacier.<br/>
		/// </remarks>
		ResourceRef CompiledLuaResource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

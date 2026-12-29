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
	/// CompanionPlatform, declared in Incom, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Incom, Whiteshark.<br/>
	/// </remarks>
	public interface ICompanionPlatform
	{
		/// <remarks>
		/// Enviroments: 'CompanionEnviromentBlazeToolsUser[]' in Incom, Whiteshark.<br/>
		/// Flags: none in Incom, Whiteshark.<br/>
		/// </remarks>
		IList<ICompanionEnviromentBlazeToolsUser> Enviroments
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Platform: 'GamePlatform' in Incom, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Whiteshark.<br/>
		/// Default: 0 in Incom, Whiteshark.<br/>
		/// </remarks>
		GamePlatform Platform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

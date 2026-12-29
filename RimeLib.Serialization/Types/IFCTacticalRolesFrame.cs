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
	/// FCTacticalRolesFrame, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IFCTacticalRolesFrame :
		IDataContainer
	{
		/// <remarks>
		/// TacticalRoles: 'TacticalRoleInfo[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<ITacticalRoleInfo> TacticalRoles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

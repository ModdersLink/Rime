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
	/// PrivilegeRequestEntityData, declared in Excalibur, Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Roboto.<br/>
	/// </remarks>
	public interface IPrivilegeRequestEntityData :
		IEntityData
	{
		/// <summary>
		/// The type of PrivilegeRequestEntityData.RequestedPrivilege, which differs between games.
		/// </summary>
		/// <remarks>
		/// GstOnlinePermission: 'GstOnlinePermission' from Excalibur.<br/>
		/// OnlinePrivilege: 'OnlinePrivilege' from Genesis, Roboto.<br/>
		/// </remarks>
		public union RequestedPrivilegeUnion(GstOnlinePermission, OnlinePrivilege);

		/// <remarks>
		/// RequestedPrivilege: 'GstOnlinePermission' in Excalibur, 'OnlinePrivilege' in Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: 0 in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		RequestedPrivilegeUnion RequestedPrivilege
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShowResolutionUI: 'Boolean' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: false in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		bool ShowResolutionUI
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

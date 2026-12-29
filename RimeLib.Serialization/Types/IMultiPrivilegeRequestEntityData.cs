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
	/// MultiPrivilegeRequestEntityData, declared in Excalibur, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Roboto.<br/>
	/// </remarks>
	public interface IMultiPrivilegeRequestEntityData :
		IEntityData
	{
		/// <summary>
		/// The type of MultiPrivilegeRequestEntityData.RequestedPrivileges, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;GstOnlinePermission&gt;: 'GstOnlinePermission[]' from Excalibur.<br/>
		/// IList&lt;OnlinePrivilege&gt;: 'OnlinePrivilege[]' from Roboto.<br/>
		/// </remarks>
		public union RequestedPrivilegesUnion(IList<GstOnlinePermission>, IList<OnlinePrivilege>);

		/// <remarks>
		/// ShowResolutionString: 'CString' in Excalibur, Roboto.<br/>
		/// Flags: LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: "" in Excalibur, Roboto.<br/>
		/// </remarks>
		string ShowResolutionString
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequestedPrivileges: 'GstOnlinePermission[]' in Excalibur, 'OnlinePrivilege[]' in Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		RequestedPrivilegesUnion RequestedPrivileges
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShowResolutionUI: 'Boolean' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: false in Excalibur, Roboto.<br/>
		/// </remarks>
		bool ShowResolutionUI
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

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
	/// RichPresenceString, declared in DAI, Glacier, Kingston, NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI, Glacier, Kingston, NFS12.<br/>
	/// </remarks>
	public interface IRichPresenceString :
		IAsset,
		IDataContainer
	{
		/// <summary>
		/// The type of RichPresenceString.Sid, which differs between games.
		/// </summary>
		/// <remarks>
		/// string: 'CString' from Glacier.<br/>
		/// ILocalizedStringId?: 'LocalizedStringId' from Kingston.<br/>
		/// </remarks>
		public union SidUnion(string, ILocalizedStringId?);

		/// <remarks>
		/// Description: 'CString' in DAI, NFS12.<br/>
		/// Flags: LayoutImmutable in DAI, NFS12.<br/>
		/// Default: "" in DAI, NFS12.<br/>
		/// </remarks>
		string Description
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Mode: 'UInt64' in DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, NFS12.<br/>
		/// Default: 0 in DAI, NFS12.<br/>
		/// </remarks>
		ulong Mode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Joinable: 'UInt32' in DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, NFS12.<br/>
		/// Default: 0 in DAI, NFS12.<br/>
		/// </remarks>
		uint Joinable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PC_STRING_ID: 'CString' in DAI, NFS12.<br/>
		/// Flags: LayoutImmutable in DAI, NFS12.<br/>
		/// Default: "" in DAI, NFS12.<br/>
		/// </remarks>
		string PC_STRING_ID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NP_STRING_ID: 'CString' in DAI, NFS12.<br/>
		/// Flags: LayoutImmutable in DAI, NFS12.<br/>
		/// Default: "" in DAI, NFS12.<br/>
		/// </remarks>
		string NP_STRING_ID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HAL_ID: 'CString' in DAI, NFS12.<br/>
		/// Flags: LayoutImmutable in DAI, NFS12.<br/>
		/// Default: "" in DAI, NFS12.<br/>
		/// </remarks>
		string HAL_ID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// XBOX_ORDER: 'UInt32' in DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, NFS12.<br/>
		/// Default: 0 in DAI, NFS12.<br/>
		/// </remarks>
		uint XBOX_ORDER
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Sid: 'CString' in Glacier, 'LocalizedStringId' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: "" in Glacier.<br/>
		/// </remarks>
		SidUnion Sid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// XdpName: 'CString' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, LayoutImmutable in Kingston.<br/>
		/// Default: "" in Glacier, Kingston.<br/>
		/// </remarks>
		string XdpName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

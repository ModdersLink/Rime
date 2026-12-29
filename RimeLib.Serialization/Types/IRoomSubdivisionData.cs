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
	/// RoomSubdivisionData, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond.<br/>
	/// </remarks>
	public interface IRoomSubdivisionData
	{
		/// <remarks>
		/// ExternalPortalConnections: 'PortalConnectionData[]' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IList<IPortalConnectionData> ExternalPortalConnections
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExternalDoorConnections: 'PortalConnectionData[]' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IList<IPortalConnectionData> ExternalDoorConnections
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubdivisionWorldAnchorTag: 'UInt64' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0 in Beyond.<br/>
		/// </remarks>
		ulong SubdivisionWorldAnchorTag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubdivisionName: 'CString' in Beyond.<br/>
		/// Flags: LayoutImmutable in Beyond.<br/>
		/// Default: "" in Beyond.<br/>
		/// </remarks>
		string SubdivisionName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PortalConnections: 'PortalConnectionData[]' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IList<IPortalConnectionData> PortalConnections
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

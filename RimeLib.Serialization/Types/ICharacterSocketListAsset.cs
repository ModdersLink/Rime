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
	/// CharacterSocketListAsset, declared in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface ICharacterSocketListAsset :
		IAsset
	{
		/// <summary>
		/// The type of CharacterSocketListAsset.GameplaySockets, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;ISocketData?&gt;: 'SocketData[]' from Casablanca, Contact, Havana, Incom, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// IList&lt;IDataContainer?&gt;: 'DataContainer[]' from MOHW.<br/>
		/// </remarks>
		public union GameplaySocketsUnion(IList<ISocketData?>, IList<IDataContainer?>);

		/// <remarks>
		/// GameplaySockets: 'SocketData[]' in Casablanca, Contact, Havana, Incom, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark, 'DataContainer[]' in MOHW.<br/>
		/// Flags: none in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		GameplaySocketsUnion GameplaySockets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugAllowPreview: 'Boolean' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		bool DebugAllowPreview
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LinkedTo: 'DataContainer[]' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IList<IDataContainer?> LinkedTo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VisualSockets: 'DataContainer[]' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IList<IDataContainer?> VisualSockets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RigidVisualSockets: 'SocketData[]' in NFS12, Venice.<br/>
		/// Flags: none in NFS12, Venice.<br/>
		/// </remarks>
		IList<ISocketData?> RigidVisualSockets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkinnedVisualSockets: 'SocketData[]' in NFS12, Venice.<br/>
		/// Flags: none in NFS12, Venice.<br/>
		/// </remarks>
		IList<ISocketData?> SkinnedVisualSockets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

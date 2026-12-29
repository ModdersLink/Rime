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
	/// StatEventTriggerEntityData, declared in Casablanca, DAI, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, DAI, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IStatEventTriggerEntityData :
		IEntityData,
		IGameEntityData
	{
		/// <summary>
		/// The type of StatEventTriggerEntityData.ParamX, which differs between games.
		/// </summary>
		/// <remarks>
		/// IStatsCategoryBaseData?: 'StatsCategoryBaseData' from Havana, Incom, Walrus.<br/>
		/// string: 'CString' from PVZGW2.<br/>
		/// </remarks>
		public union ParamXUnion(IStatsCategoryBaseData?, string);

		/// <summary>
		/// The type of StatEventTriggerEntityData.ParamY, which differs between games.
		/// </summary>
		/// <remarks>
		/// IStatsCategoryBaseData?: 'StatsCategoryBaseData' from Havana, Incom, Walrus.<br/>
		/// string: 'CString' from PVZGW2.<br/>
		/// </remarks>
		public union ParamYUnion(IStatsCategoryBaseData?, string);

		/// <remarks>
		/// TargetContext: 'PersistenceContextObject' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Blittable in Glacier, Kingston.<br/>
		/// Default: { ContextType: 0, ContextId: -1 } in Glacier, { ContextId: -1, ContextType: 0 } in Kingston.<br/>
		/// </remarks>
		IPersistenceContextObject? TargetContext
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Event: 'StatEventData' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IStatEventData? Event
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatEvent: 'StatEvent' in DAI, Havana, Incom, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: 3 in DAI, 356 in Havana, 109 in Incom, 0 in NFS12, 203 in PVZGW1, Warsaw, 213 in PVZGW2, 248 in Tunguska, 108 in Venice, 87 in Walrus, 67 in Whiteshark.<br/>
		/// </remarks>
		StatEvent StatEvent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MiscParamX: 'CString' in DAI, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: LayoutImmutable in DAI, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: "" in DAI, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		string MiscParamX
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MiscParamY: 'CString' in DAI, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: LayoutImmutable in DAI, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: "" in DAI, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		string MiscParamY
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SendToAll: 'Boolean' in DAI, MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, MOHW, Venice.<br/>
		/// Default: false in DAI, Venice.<br/>
		/// </remarks>
		bool SendToAll
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParamX: 'StatsCategoryBaseData' in Havana, Incom, Walrus, 'CString' in PVZGW2.<br/>
		/// Flags: none in Havana, Incom, Walrus, LayoutImmutable in PVZGW2.<br/>
		/// Default: "" in PVZGW2.<br/>
		/// </remarks>
		ParamXUnion ParamX
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParamY: 'StatsCategoryBaseData' in Havana, Incom, Walrus, 'CString' in PVZGW2.<br/>
		/// Flags: none in Havana, Incom, Walrus, LayoutImmutable in PVZGW2.<br/>
		/// Default: "" in PVZGW2.<br/>
		/// </remarks>
		ParamYUnion ParamY
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SendTo: 'StatEventCast' in Havana, PVZGW1, PVZGW2, PVZGW3, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, PVZGW2, PVZGW3, Tunguska, Warsaw.<br/>
		/// Default: 0 in Havana, PVZGW1, PVZGW2, PVZGW3, Tunguska, Warsaw.<br/>
		/// </remarks>
		StatEventCast SendTo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Actors: 'QueryEntityResult' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Incom, Walrus, Blittable in Whiteshark.<br/>
		/// Default: { QueryEntityResultUniquID: 0, Unused: 0 } in Incom, Walrus, { PointerCastToInt: 0 } in Whiteshark.<br/>
		/// </remarks>
		IQueryEntityResult Actors
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Value: 'Float32' in Incom, PVZGW1, PVZGW2, PVZGW3, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, PVZGW1, PVZGW2, PVZGW3, Walrus, Whiteshark.<br/>
		/// Default: 1.0 in Incom, Walrus, Whiteshark, 0.0 in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParamXRef: 'StatsCategoryBaseData' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IStatsCategoryBaseData? ParamXRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParamYRef: 'StatsCategoryBaseData' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IStatsCategoryBaseData? ParamYRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatEventData: 'StatEventData' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IStatEventData? StatEventData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

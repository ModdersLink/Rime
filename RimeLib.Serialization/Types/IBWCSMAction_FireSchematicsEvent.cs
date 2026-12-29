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
	/// BWCSMAction_FireSchematicsEvent, declared in Beyond, Contact, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Morrison.<br/>
	/// </remarks>
	public interface IBWCSMAction_FireSchematicsEvent :
		IBWCSMAction
	{
		/// <summary>
		/// The type of BWCSMAction_FireSchematicsEvent.TargetEntityProvider, which differs between games.
		/// </summary>
		/// <remarks>
		/// IEntityProvider?: 'EntityProvider' from Beyond, Contact.<br/>
		/// IEntityListProvider?: 'EntityListProvider' from Morrison.<br/>
		/// </remarks>
		public union TargetEntityProviderUnion(IEntityProvider?, IEntityListProvider?);

		/// <remarks>
		/// TargetEntityProvider: 'EntityProvider' in Beyond, Contact, 'EntityListProvider' in Morrison.<br/>
		/// Flags: none in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		TargetEntityProviderUnion TargetEntityProvider
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnStartEvents: 'ParameterizedEvent[]' in Beyond, Contact, Morrison.<br/>
		/// Flags: none in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		IList<IParameterizedEvent?> OnStartEvents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnEndEvents: 'ParameterizedEvent[]' in Beyond, Contact, Morrison.<br/>
		/// Flags: none in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		IList<IParameterizedEvent?> OnEndEvents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SuppressInvalidEntities: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool SuppressInvalidEntities
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

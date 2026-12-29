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
	/// MultiActorPartnerSpec, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IMultiActorPartnerSpec :
		IDataContainer
	{
		/// <remarks>
		/// WaitingAction: 'SpatialAmbientAction' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		ISpatialAmbientAction? WaitingAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NonSyncRegularAction: 'SpatialAmbientAction' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		ISpatialAmbientAction? NonSyncRegularAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NonSyncActingRef: 'AmbientActingReference' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IAmbientActingReference? NonSyncActingRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WaitingActingRef: 'AmbientActingReference' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IAmbientActingReference? WaitingActingRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Condition: 'BoolProvider' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IBoolProvider? Condition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayNonSyncAction: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool PlayNonSyncAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

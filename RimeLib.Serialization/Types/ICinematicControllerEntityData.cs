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
	/// CinematicControllerEntityData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface ICinematicControllerEntityData :
		IEntityData
	{
		/// <remarks>
		/// _field_0xea9709f5: 'CinematicConditionData[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<ICinematicConditionData?> _field_0xea9709f5
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FinishChecks: 'CinematicConditionData[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<ICinematicConditionData?> FinishChecks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CinematicTags: 'CinematicTagsSelection' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { InternalCinematicTags: null } in Glacier.<br/>
		/// </remarks>
		ICinematicTagsSelection CinematicTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Interface: 'CinematicControllerInterfaceType' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 1 in Glacier.<br/>
		/// </remarks>
		CinematicControllerInterfaceType Interface
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SynchronizationMode: 'CinematicControllerSynchronizationMode' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 1 in Glacier.<br/>
		/// </remarks>
		CinematicControllerSynchronizationMode SynchronizationMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

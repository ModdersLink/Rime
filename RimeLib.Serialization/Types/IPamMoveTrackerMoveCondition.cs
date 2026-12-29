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
	/// PamMoveTrackerMoveCondition, declared in Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Pamplona.<br/>
	/// </remarks>
	public interface IPamMoveTrackerMoveCondition
	{
		/// <remarks>
		/// MoveCondition: 'AntRef' in Pamplona.<br/>
		/// Flags: Blittable in Pamplona.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Pamplona.<br/>
		/// </remarks>
		IAntRef MoveCondition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Event: 'EventSpec' in Pamplona.<br/>
		/// Flags: Blittable in Pamplona.<br/>
		/// Default: { Id: 0 } in Pamplona.<br/>
		/// </remarks>
		IEventSpec Event
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

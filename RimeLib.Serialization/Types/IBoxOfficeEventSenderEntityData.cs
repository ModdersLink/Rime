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
	/// BoxOfficeEventSenderEntityData, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface IBoxOfficeEventSenderEntityData :
		IEntityData
	{
		/// <remarks>
		/// EventInfoToSend: 'BoxOfficeEventWithValues' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// Default: { ParamValues: null, EventId: 0 } in Talladega.<br/>
		/// </remarks>
		IBoxOfficeEventWithValues EventInfoToSend
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EventSystem: 'BoxOfficeEventSystemDescription' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IBoxOfficeEventSystemDescription? EventSystem
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

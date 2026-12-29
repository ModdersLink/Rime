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
	/// TimedEventGroupData, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface ITimedEventGroupData :
		IDataContainer
	{
		/// <remarks>
		/// RuleIDs: 'CString[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<string> RuleIDs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EventData: 'TimedEventData' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		ITimedEventData? EventData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubEvents: 'TimedEventData[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<ITimedEventData?> SubEvents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NeedsJoining: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool NeedsJoining
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

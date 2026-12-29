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
	/// UrgencySetData, declared in Havana, MOHW, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, MOHW, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IUrgencySetData :
		IDataContainer
	{
		/// <remarks>
		/// Name: 'CString' in MOHW, Venice.<br/>
		/// Flags: LayoutImmutable in MOHW, Venice.<br/>
		/// Default: "" in MOHW, Venice.<br/>
		/// </remarks>
		string Name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UrgencyModifiers: 'UrgencyModifierData[]' in MOHW, Venice.<br/>
		/// Flags: none in MOHW, Venice.<br/>
		/// </remarks>
		IList<IUrgencyModifierData> UrgencyModifiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

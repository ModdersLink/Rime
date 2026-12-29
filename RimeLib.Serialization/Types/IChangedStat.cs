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
	/// ChangedStat, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact.<br/>
	/// </remarks>
	public interface IChangedStat
	{
		/// <remarks>
		/// StatName: 'CString' in Contact.<br/>
		/// Flags: LayoutImmutable in Contact.<br/>
		/// Default: "" in Contact.<br/>
		/// </remarks>
		string StatName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Value: 'StatValue' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { CurrentValue: 0.0, ReferenceValue: 0.0, OriginalValue: 0.0 } in Contact.<br/>
		/// </remarks>
		IStatValue Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

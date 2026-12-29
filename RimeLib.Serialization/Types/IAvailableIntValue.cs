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
	/// AvailableIntValue, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Glacier, Kingston.<br/>
	/// </remarks>
	public interface IAvailableIntValue
	{
		/// <remarks>
		/// DefaultValue: 'Int32' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		int DefaultValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Behavior: 'PrivateGamesMutatorBehaviour' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0 in Casablanca.<br/>
		/// </remarks>
		PrivateGamesMutatorBehaviour Behavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AvailableIntValues: 'AvailableIntValues' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// Default: { ValueType: 0, Range: { MinValue: 0, MaxValue: 0 }, SparseValues: { Values: null } } in Casablanca, { SparseValues: { Values: null }, Range: { MaxValue: 0, MinValue: 0 }, ValueType: 0 } in Glacier, { SparseValues: { Values: null }, Range: { MinValue: 0, MaxValue: 0 }, ValueType: 0 } in Kingston.<br/>
		/// </remarks>
		IAvailableIntValues AvailableIntValues
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

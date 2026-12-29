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
	/// AIUnstuckActionList, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier.<br/>
	/// </remarks>
	public interface IAIUnstuckActionList
	{
		/// <remarks>
		/// _field_0x1e867341: '_type_0xb31880ce' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { _field_0xebb1f72a: null, _field_0xeb07d79f: { _field_0x05563438: 45.0, MaxFailures: 4 }, _field_0x31ce55f8: { _field_0x05563438: 45.0, MaxFailures: 4 }, _field_0xbc14f8a5: { _field_0x05563438: 45.0, MaxFailures: 4 }, _field_0xce99a015: 15 } in Glacier.<br/>
		/// </remarks>
		I_type_0xb31880ce _field_0x1e867341
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnstuckActions: 'AIUnstuckAction[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IAIUnstuckAction?> UnstuckActions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

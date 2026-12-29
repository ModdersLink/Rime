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
	/// DebugPropertyBus, declared in FC26, Glacier, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26, Glacier, Madden26.<br/>
	/// </remarks>
	public interface IDebugPropertyBus :
		IDataContainer
	{
		/// <remarks>
		/// PropertyValues: 'DebugProperty[]' in FC26, Glacier, Madden26.<br/>
		/// Flags: none in FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IList<IDebugProperty?> PropertyValues
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Name: 'CString' in FC26, Glacier, Madden26.<br/>
		/// Flags: none in FC26, Glacier, Madden26.<br/>
		/// Default: "" in FC26, Glacier, Madden26.<br/>
		/// </remarks>
		string Name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugType: 'DebugPropertyType' in FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in FC26, Glacier, Madden26.<br/>
		/// </remarks>
		DebugPropertyType DebugType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

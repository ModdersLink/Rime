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
	/// DiceUIWorldIconInterfaceThrottlingAsset, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IDiceUIWorldIconInterfaceThrottlingAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// ThrottlingData: 'InterfaceThrottlingEntry[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IInterfaceThrottlingEntry> ThrottlingData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// targetInterface: 'DicePropertyInterfaceAsset' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IDicePropertyInterfaceAsset? targetInterface
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PropertyThrottling: 'DiceUIWorldIconPropertyInterfaceThrottlingEntry[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IDiceUIWorldIconPropertyInterfaceThrottlingEntry> PropertyThrottling
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

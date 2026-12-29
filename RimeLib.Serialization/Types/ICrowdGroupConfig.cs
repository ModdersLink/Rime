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
	/// CrowdGroupConfig, declared in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Pamplona, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Pamplona, Roboto, Talladega.<br/>
	/// </remarks>
	public interface ICrowdGroupConfig
	{
		/// <summary>
		/// The type of CrowdGroupConfig.PartsInGroup, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;byte&gt;: 'UInt8[]' from Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// IList&lt;uint&gt;: 'UInt32[]' from Pamplona.<br/>
		/// </remarks>
		public union PartsInGroupUnion(IList<byte>, IList<uint>);

		/// <remarks>
		/// PartsInGroup: 'UInt8[]' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega, 'UInt32[]' in Pamplona.<br/>
		/// Flags: none in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Pamplona, Roboto, Talladega.<br/>
		/// </remarks>
		PartsInGroupUnion PartsInGroup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

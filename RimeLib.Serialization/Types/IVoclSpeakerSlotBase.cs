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
	/// VoclSpeakerSlotBase, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IVoclSpeakerSlotBase :
		IDataContainer
	{
		/// <remarks>
		/// Name: 'CString' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		string Name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SourcePool: 'VoclSourcePool' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IVoclSourcePool? SourcePool
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Filters: 'VoclSourceFilter[]' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<IVoclSourceFilter?> Filters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NameHash: 'UInt32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		uint NameHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

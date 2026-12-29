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
	/// ExtraSpawnDataInstanceData, declared in Beyond, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Glacier.<br/>
	/// </remarks>
	public interface IExtraSpawnDataInstanceData
	{
		/// <remarks>
		/// Data: 'UInt8[]' in Beyond, Glacier.<br/>
		/// Flags: none in Beyond, Glacier.<br/>
		/// </remarks>
		IList<byte> Data
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DataType: 'Guid' in Beyond, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Blittable in Glacier.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Beyond, Glacier.<br/>
		/// </remarks>
		Guid DataType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

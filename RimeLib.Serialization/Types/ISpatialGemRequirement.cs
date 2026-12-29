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
	/// SpatialGemRequirement, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier.<br/>
	/// </remarks>
	public interface ISpatialGemRequirement
	{
		/// <remarks>
		/// RelationRequirement: 'GemRelationRequirement' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { RelationRequirements: null, RestrictRelationGemTypes: false } in Glacier.<br/>
		/// </remarks>
		IGemRelationRequirement RelationRequirement
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GemType: 'GemType' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IGemType? GemType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RootRequirement: 'GemRootRequirement' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { MaxCount: -1, MinCount: 0, HasRootRequirement: false } in Glacier.<br/>
		/// </remarks>
		IGemRootRequirement RootRequirement
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinCount: 'Int32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		int MinCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxCount: 'Int32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: -1 in Glacier.<br/>
		/// </remarks>
		int MaxCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

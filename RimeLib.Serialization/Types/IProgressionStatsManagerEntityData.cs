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
	/// ProgressionStatsManagerEntityData, declared in Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Roboto.<br/>
	/// </remarks>
	public interface IProgressionStatsManagerEntityData :
		IEntityData
	{
		/// <remarks>
		/// ProgressionTreeRoot: 'ProgressionTreeNode' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// Default: { Children: null, NodeTag: null } in Roboto.<br/>
		/// </remarks>
		IProgressionTreeNode ProgressionTreeRoot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SealedProgressionData: 'ProgressionData' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IProgressionData? SealedProgressionData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OrderOverrides: 'ProgressionCategory[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<IProgressionCategory> OrderOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProgressionData: 'ProgressionData' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IProgressionData? ProgressionData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProgressionCategories: 'ProgressionCategory[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<IProgressionCategory> ProgressionCategories
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
